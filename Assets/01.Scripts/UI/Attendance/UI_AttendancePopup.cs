using System;
using UnityEngine;
using UnityEngine.UI;

// 출석 창. 켜질 때 7칸에 보상을 채우고, 닫기 버튼으로 꺼진다.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private GameObject _readyGlow;
    [SerializeField] private GameObject _fxGlow;
    [SerializeField] private GameObject _fxRays;
    [SerializeField] private GameObject _fxSparkle;
    [SerializeField] private GameObject _confetti;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫도록 연결한다.
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    private void OnEnable()
    {
        // 칸마다 그 일차의 보상과 재화 아이콘을 채운다. 1번 칸이 1일차다.
        for (int i = 0; i < _slots.Length; i++)
        {
            AttendanceReward reward = AttendanceManager.Instance.GetReward(i + 1);
            _slots[i].Show(reward, GetIcon(reward.Type));
        }

        // 수령은 아직 없으므로 받기 버튼을 누를 수 없게 둔다.
        _claimButton.interactable = false;

        // 수령 연출을 모두 끈다.
        _readyGlow.SetActive(false);
        _fxGlow.SetActive(false);
        _fxRays.SetActive(false);
        _fxSparkle.SetActive(false);
        _confetti.SetActive(false);
    }

    private void OnCloseButtonClicked()
    {
        // 창을 끈다.
        gameObject.SetActive(false);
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
