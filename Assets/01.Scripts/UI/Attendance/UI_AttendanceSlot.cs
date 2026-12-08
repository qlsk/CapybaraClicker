using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나. 보상 금액, 재화 아이콘, 받은 표시를 보여 준다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _checkIcon;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;
    [SerializeField] private GameObject _sparkle;

    // 받은 칸의 아이콘 알파와 칸 배경 색. 받을 수 있는 칸은 아이콘이 불투명하고 노란 배경이 켜진다.
    private const float ClaimedCoinAlpha = 0.5f;
    private static readonly Color ClaimedBgColor = new Color(0.8f, 0.72f, 0.64f, 1f);

    public void Show(AttendanceReward reward, Sprite icon, bool isClaimed, bool isReady)
    {
        // 보상이 없으면 칸을 채울 수 없다.
        if (reward == null) throw new ArgumentNullException(nameof(reward));

        // "+100 골드"처럼 금액과 재화 이름을 넣고, 재화 아이콘을 넣는다.
        _amountText.text = $"+{reward.Amount.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        _coinImage.sprite = icon;

        // 받은 칸은 아이콘을 반투명하게, 나머지는 불투명하게 둔다.
        Color coinColor = _coinImage.color;
        coinColor.a = isClaimed ? ClaimedCoinAlpha : 1f;
        _coinImage.color = coinColor;

        // 받은 칸은 체크를 켜고, 아니면 끈다.
        _check.SetActive(isClaimed);
        _checkIcon.SetActive(isClaimed);

        // 받을 수 있는 칸만 노란 배경을 켠다. 받은 칸은 노란 배경을 끄고 원래 칸 배경을 살짝 어둡게 한다. ReadyBg가 없는 칸은 건너뛴다.
        _highlight.SetActive(isReady);
        if (_readyBg != null)
        {
            _readyBg.SetActive(isReady);
        }

        // 칸 배경 이미지가 없는 칸(7일차)은 건너뛴다.
        if (TryGetComponent(out Image background))
        {
            background.color = isClaimed ? ClaimedBgColor : Color.white;
        }

        // 반짝임과 완료 덮개는 이번 이슈에서 늘 끈다.
        _doneCover.SetActive(false);
        _sparkle.SetActive(false);
    }

    private string GetCurrencyName(CurrencyType type)
    {
        // 재화 종류에 맞는 이름을 고르고, 골드·젬이 아니면 막는다.
        switch (type)
        {
            case CurrencyType.Gold:
                return "골드";
            case CurrencyType.Gem:
                return "젬";
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "출석 보상 이름은 골드와 젬만 있습니다.");
        }
    }
}
