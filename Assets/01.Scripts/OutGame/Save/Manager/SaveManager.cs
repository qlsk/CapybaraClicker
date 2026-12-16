using Cysharp.Threading.Tasks;
using UnityEngine;

// 게임 데이터를 언제 저장할지 정하는 매니저. 바뀐 것이 있으면 일정 간격마다, 그리고 앱이 백그라운드로 가거나 꺼질 때 저장하고, 출석 보상을 받으면 바로 저장한다.
public class SaveManager : SingletonBehaviour<SaveManager>
{
    private const float SaveInterval = 5f;

    private bool _isDirty;
    private float _saveTimer;

    private void OnEnable()
    {
        // 재화나 업그레이드가 바뀌면 저장할 것이 생겼다고 표시한다.
        CurrencyManager.Instance.OnCurrencyChanged += MarkDirty;
        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;

        // 출석 보상을 받으면 간격을 기다리지 않고 바로 모두 저장한다.
        AttendanceManager.Instance.OnAttendanceChanged += SaveAll;
    }

    private void OnDisable()
    {
        // 종료 중에는 다른 매니저가 먼저 파괴됐을 수 있으므로 있을 때만 해제한다.
        CurrencyManager currencyManager = CurrencyManager.Instance;
        if (currencyManager != null) currencyManager.OnCurrencyChanged -= MarkDirty;

        UpgradeManager upgradeManager = UpgradeManager.Instance;
        if (upgradeManager != null) upgradeManager.OnUpgradeChanged -= OnUpgradeChanged;

        AttendanceManager attendanceManager = AttendanceManager.Instance;
        if (attendanceManager != null) attendanceManager.OnAttendanceChanged -= SaveAll;
    }

    private void Update()
    {
        // 저장 간격이 지날 때까지 기다린다. 일시 정지 중에도 흐르도록 unscaled 시간을 쓴다.
        _saveTimer += Time.unscaledDeltaTime;
        if (_saveTimer < SaveInterval) return;

        // 간격이 지나면 바뀐 것이 있을 때만 저장한다.
        _saveTimer = 0;
        SaveIfDirty();
    }

    private void OnApplicationPause(bool paused)
    {
        // 모바일에서 백그라운드로 갈 때 저장한다. 강제 종료 전 마지막으로 확실히 불리는 시점이다.
        if (paused) SaveIfDirty();
    }

    private void OnApplicationQuit()
    {
        // 정상 종료할 때 남은 변경을 저장한다.
        SaveIfDirty();
    }

    private void MarkDirty()
    {
        // 다음 저장 시점에 저장하도록 표시만 한다.
        _isDirty = true;
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 어떤 업그레이드가 바뀌었든 저장할 것이 생겼다고 표시한다.
        MarkDirty();
    }

    private void SaveIfDirty()
    {
        // 바뀐 것이 없으면 저장하지 않는다.
        if (!_isDirty) return;

        // 바뀐 것이 있으면 모두 저장한다.
        SaveAll();
    }

    private void SaveAll()
    {
        // 보상을 잃지 않도록 재화 → 출석 → 업그레이드 순서로 각 매니저에게 저장을 맡긴다.
        CurrencyManager.Instance.Save();
        AttendanceManager.Instance.Save();
        UpgradeManager.Instance.Save();

        // 재화와 업그레이드를 모두 담은 진행 데이터를 서버에 한 번만 보낸다. LoginScene을 거치지 않았으면 매니저가 없다.
        PlayerDataManager playerDataManager = PlayerDataManager.Instance;
        if (playerDataManager != null) playerDataManager.SaveAsync().Forget();

        // 모두 저장했으므로 표시를 끈다.
        _isDirty = false;
    }
}
