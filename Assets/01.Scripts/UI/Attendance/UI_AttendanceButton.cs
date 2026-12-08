using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼. 누르면 꺼져 있는 출석 창을 열고, 오늘 받을 수 있으면 알림 점을 켠다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _popup;
    [SerializeField] private GameObject _redDot;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Start()
    {
        // 버튼을 누르면 출석 창을 열도록 연결한다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnEnable()
    {
        // 수령과 앱 복귀 때 다시 그리도록 구독하고, 지금 상태로 한 번 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        AttendanceManager.Instance.OnTodayRefreshed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        // 구독을 해제한다. 매니저가 먼저 사라졌으면 건너뛴다.
        AttendanceManager manager = AttendanceManager.Instance;
        if (manager == null) return;
        manager.OnAttendanceChanged -= Refresh;
        manager.OnTodayRefreshed -= Refresh;
    }

    private void OnButtonClicked()
    {
        // 그 사이 날짜가 바뀌었을 수 있으니 알림 점을 다시 그린다.
        Refresh();

        // 출석 창을 켠다. 칸 채우기는 출석 창이 켜질 때 한다.
        _popup.SetActive(true);
    }

    private void Refresh()
    {
        // 오늘 받을 수 있을 때만 알림 점을 켠다.
        _redDot.SetActive(_claimUseCase.CanExecute());
    }
}
