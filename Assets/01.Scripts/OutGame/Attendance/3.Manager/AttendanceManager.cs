using System;
using UnityEngine;

// 출석 보상 표와 출석 기록을 들고, 일차별 보상을 알려 주고 수령을 처리하는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private Attendance _attendance;
    private IDateProvider _dateProvider;

    public IReadOnlyAttendance Attendance => _attendance;
    public DateTime Today => _dateProvider.Today;
    public event Action OnAttendanceChanged;

    protected override void OnAwake()
    {
        // 보상 표가 연결되지 않았으면 보상을 알려 줄 수 없다.
        if (_rewardTable == null)
        {
            throw new InvalidOperationException($"{nameof(AttendanceManager)}에 출석 보상 표가 연결되지 않았습니다.");
        }

        // 받은 적 없는 기록과 기기 시계로 시작한다.
        _attendance = new Attendance(0, null);
        _dateProvider = new DeviceDateProvider();
    }

    public AttendanceReward GetReward(int day)
    {
        // 일차는 1부터 세므로 1보다 작거나 표의 칸 수보다 크면 막는다.
        if (day < 1 || day > _rewardTable.Rewards.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(day), day, $"일차는 1부터 {_rewardTable.Rewards.Count}까지입니다.");
        }

        // 1일차가 0번 칸이므로 하나 빼서 돌려준다.
        return _rewardTable.Rewards[day - 1];
    }

    public bool TryClaim()
    {
        // 오늘 받을 수 없으면 알리지 않고 실패한다.
        if (!_attendance.TryClaim(Today))
        {
            return false;
        }

        // 기록이 바뀌었음을 알린다.
        OnAttendanceChanged?.Invoke();
        return true;
    }
}
