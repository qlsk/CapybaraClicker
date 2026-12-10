using System;
using System.Collections.Generic;
using UnityEngine;

// 출석 보상 표와 출석 기록을 들고, 일차별 보상을 알려 주고 수령을 처리하고, 앱이 돌아오면 다시 그리라고 알리는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardLoader _attendanceRewardLoader;

    // 로더가 받아 온 보상 표. 받기 전에는 빈 표다.
    private IReadOnlyList<AttendanceReward> _rewardTable = Array.Empty<AttendanceReward>();

    private Attendance _attendance;
    private IDateProvider _dateProvider;

    // 로그인한 계정의 저장소. 로그인한 이메일이 없으면 만들지 않아 null이다.
    private IAttendanceRepository _repository;

    public IReadOnlyAttendance Attendance => _attendance;
    public DateTime Today => _dateProvider.Today;

    // 보상 표가 규칙(7칸, 금액 0보다 큼)에 맞는지. 맞지 않으면 수령을 막는다.
    public bool IsRewardTableValid { get; private set; }

    // 보상 표의 칸 수. 표가 잘못됐을 때 출석 창이 보상이 있는 칸만 채우는 데 쓴다.
    public int RewardCount => _rewardTable.Count;
    public event Action OnAttendanceChanged;

    // 오늘 날짜를 다시 확인했으니 다시 그리라는 알림. 출석 기록은 바뀌지 않았으므로 저장하지 않는다.
    public event Action OnTodayRefreshed;

    protected override void OnAwake()
    {
        // // 보상 표가 연결되지 않았으면 보상을 알려 줄 수 없다.
        // if (_rewardTable == null)
        // {
        //     throw new InvalidOperationException($"{nameof(AttendanceManager)}에 출석 보상 표가 연결되지 않았습니다.");
        // }

        // 보상 표는 로더가 받아 오면 검사한다. 로더가 없으면 표가 비어 수령이 막힌다.
        if (_attendanceRewardLoader != null)
        {
            _attendanceRewardLoader.OnLoaded += HandleRewardTableLoaded;
        }
        else
        {
            Debug.LogError($"[{nameof(AttendanceManager)}] 출석 보상 로더가 연결되지 않았습니다.");
        }

        // 오늘 날짜는 기기 시계로 정한다.
        _dateProvider = new DeviceDateProvider();

        // 로그인한 이메일을 가져온다. LoginScene을 거치지 않았으면 AccountManager가 없다.
        AccountManager accountManager = AccountManager.Instance;
        string email = accountManager != null ? accountManager.Email : null;

        // 이메일이 없으면 경고를 남기고 저장하지 않는 받은 적 없는 기록으로 둔다. LoginScene은 CurrencyManager가 연다.
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"[{nameof(AttendanceManager)}] 로그인한 이메일이 없어 출석 기록을 불러오거나 저장하지 않습니다.");
            _attendance = new Attendance(0, null);
            return;
        }

        // 로그인한 계정의 저장소를 만들고 저장된 기록을 불러온다.
        _repository = new PlayerPrefsAttendanceRepository(email);
        _attendance = _repository.Load();
    }

    protected override void OnDestroy()
    {
        // 싱글톤 등록을 풀고 로더 알림 구독을 해제한다.
        base.OnDestroy();
        if (_attendanceRewardLoader != null) _attendanceRewardLoader.OnLoaded -= HandleRewardTableLoaded;
    }

    private void HandleRewardTableLoaded()
    {
        // 로더가 받아 온 표를 들고 칸 수와 금액을 검사한다. 틀리면 오류 로그만 남기고 게임은 계속한다.
        _rewardTable = _attendanceRewardLoader.RewardTable;
        IsRewardTableValid = ValidateRewardTable();

        // 표가 늦게 왔으니 출석 화면을 다시 그리라고 알린다. 출석 기록은 그대로라 저장 알림은 쓰지 않는다.
        OnTodayRefreshed?.Invoke();
    }

    private bool ValidateRewardTable()
    {
        // 칸 수가 한 바퀴 일수와 다르면 틀린 것으로 기록한다.
        bool isValid = true;
        int daysPerCycle = global::Attendance.DaysPerCycle;
        if (RewardCount != daysPerCycle)
        {
            Debug.LogError($"[{nameof(AttendanceManager)}] 출석 보상 표의 칸 수가 {RewardCount}입니다. {daysPerCycle}칸이어야 합니다.");
            isValid = false;
        }

        // 금액이 0 이하인 칸을 모두 찾아 일차와 금액을 남긴다.
        for (int i = 0; i < RewardCount; i++)
        {
            double amount = _rewardTable[i].Amount;
            if (amount > 0) continue;
            Debug.LogError($"[{nameof(AttendanceManager)}] 출석 보상 표의 {i + 1}일차 금액이 {amount}입니다. 0보다 커야 합니다.");
            isValid = false;
        }

        // 모든 검사를 통과했는지 돌려준다.
        return isValid;
    }

    private void OnApplicationPause(bool paused)
    {
        // 백그라운드로 갈 때는 할 일이 없다.
        if (paused) return;

        // 포그라운드로 돌아오면 그 사이 날짜가 바뀌었을 수 있으니 다시 그리라고 알린다.
        OnTodayRefreshed?.Invoke();
    }

    public AttendanceReward GetReward(int day)
    {
        // 일차는 1부터 세므로 1보다 작거나 표의 칸 수보다 크면 막는다.
        if (day < 1 || day > _rewardTable.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {_rewardTable.Count}까지입니다.");
        }

        // 1일차가 0번 칸이므로 하나 빼서 돌려준다.
        return _rewardTable[day - 1];
    }

    public bool TryClaim()
    {
        // 보상 표가 잘못됐으면 기록을 바꾸지 않고 실패한다.
        if (!IsRewardTableValid) return false;

        // 오늘 받을 수 없으면 알리지 않고 실패한다.
        if (!_attendance.TryClaim(Today))
        {
            return false;
        }

        // 기록이 바뀌었음을 알린다.
        OnAttendanceChanged?.Invoke();
        return true;
    }

    public void Save()
    {
        // 로그인한 계정의 저장소가 없으면 어디에도 쓰지 않는다.
        if (_repository == null) return;

        // 출석 기록을 저장소에 쓴다. 언제 부를지는 SaveManager가 정한다.
        _repository.Save(_attendance);
    }
}
