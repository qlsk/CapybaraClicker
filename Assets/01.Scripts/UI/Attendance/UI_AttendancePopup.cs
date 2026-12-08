using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창. 켜질 때 7칸에 보상과 받은 표시를 채우고, 받기 버튼으로 오늘 보상을 받고, 닫기 버튼으로 꺼진다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private GameObject _readyGlow;
    [SerializeField] private GameObject _fxGlow;
    [SerializeField] private GameObject _fxRays;
    [SerializeField] private GameObject _fxSparkle;
    [SerializeField] private GameObject _confetti;

    [SerializeField] private RectTransform _window;
    [SerializeField] private CanvasGroup _canvasGroup;

    // 열고 닫는 연출의 시간(초)과 시작·끝 크기.
    private const float OpenDuration = 0.3f;
    private const float CloseDuration = 0.2f;
    private const float HiddenScale = 0.8f;

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();
    private Sequence _tween;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫도록 연결한다.
        _closeButton.onClick.AddListener(OnCloseButtonClicked);

        // 받기 버튼을 누르면 오늘 보상을 받도록 연결한다.
        _claimButton.onClick.AddListener(OnClaimButtonClicked);
    }

    private void OnEnable()
    {
        // 출석 기록이 바뀌면 다시 그리도록 구독하고, 지금 상태로 한 번 그린다.
        AttendanceManager.Instance.OnAttendanceChanged += Refresh;
        Refresh();

        // 투명하고 작은 모습에서 시작해 나타나며 커진다.
        _tween?.Kill();
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = true;
        _window.localScale = Vector3.one * HiddenScale;
        _tween = DOTween.Sequence()
            .Join(_canvasGroup.DOFade(1f, OpenDuration))
            .Join(_window.DOScale(1f, OpenDuration).SetEase(Ease.OutBack))
            .SetUpdate(true);
    }

    private void OnDisable()
    {
        // 진행 중인 연출을 멈추고 다음에 열 때를 위해 되돌린다.
        _tween?.Kill();
        _canvasGroup.interactable = true;

        // 구독을 해제한다. 매니저가 먼저 사라졌으면 건너뛴다.
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
        }
    }

    private void OnClaimButtonClicked()
    {
        // 오늘 보상을 받는다. 화면은 출석 변경 알림으로 다시 그린다.
        _claimUseCase.Execute();
    }

    private void Refresh()
    {
        // 오늘 기준 받은 칸 수를 구한다.
        AttendanceManager manager = AttendanceManager.Instance;
        int claimedCount = manager.Attendance.GetClaimedCountOn(manager.Today);

        // 오늘 받을 수 있는지 구한다.
        bool canClaim = _claimUseCase.CanExecute();

        // 칸마다 그 일차의 보상, 재화 아이콘, 받은 표시를 채운다. 1번 칸이 1일차이고, 받을 수 있으면 받은 칸 수 다음 칸이 오늘 칸이다.
        for (int i = 0; i < _slots.Length; i++)
        {
            AttendanceReward reward = manager.GetReward(i + 1);
            _slots[i].Show(reward, GetIcon(reward.Type), i < claimedCount, canClaim && i == claimedCount);
        }

        // 받을 수 있을 때만 받기 버튼을 켜고 안내 문구를 바꾼다.
        _claimButton.interactable = canClaim;
        _messageText.text = canClaim ? "오늘 출석 보상을 받으세요." : "내일 다시 와 주세요.";

        // 수령 연출을 모두 끈다.
        _readyGlow.SetActive(false);
        _fxGlow.SetActive(false);
        _fxRays.SetActive(false);
        _fxSparkle.SetActive(false);
        _confetti.SetActive(false);
    }

    private void OnCloseButtonClicked()
    {
        // 닫는 중에는 버튼을 막고, 작아지며 사라진 뒤 창을 끈다.
        _tween?.Kill();
        _canvasGroup.interactable = false;
        _tween = DOTween.Sequence()
            .Join(_canvasGroup.DOFade(0f, CloseDuration))
            .Join(_window.DOScale(HiddenScale, CloseDuration).SetEase(Ease.InBack))
            .SetUpdate(true)
            .OnComplete(() => gameObject.SetActive(false));
    }

    private Sprite GetIcon(CurrencyType type)
    {
        // 재화 종류에 맞는 아이콘을 고르고, 골드·젬이 아니면 막는다.
        switch (type)
        {
            case CurrencyType.Gold:
                return _goldIcon;
            case CurrencyType.Gem:
                return _gemIcon;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "출석 보상 아이콘은 골드와 젬만 있습니다.");
        }
    }
}
