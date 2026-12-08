using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나. 보상 금액, 재화 아이콘, 받은 표시와 오늘 칸 강조를 보여 준다.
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

    // 받은 칸의 재화 아이콘 알파.
    private const float ClaimedCoinAlpha = 0.5f;

    public void Show(AttendanceReward reward, Sprite icon, bool isClaimed, bool isReady)
    {
        // 보상이 없으면 칸을 채울 수 없다.
        if (reward == null) throw new ArgumentNullException(nameof(reward));

        // "+100 골드"처럼 금액과 재화 이름을 넣고, 재화 아이콘을 넣는다.
        _amountText.text = $"+{reward.Amount.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        _coinImage.sprite = icon;
        _coinImage.gameObject.SetActive(true);

        // 오늘 칸 강조와 받은 표시를 켜고 끈다.
        SetMarks(isClaimed, isReady);

        // 받은 칸은 재화 아이콘을 흐리게, 나머지 칸은 또렷하게 둔다.
        Color coinColor = _coinImage.color;
        coinColor.a = isClaimed ? ClaimedCoinAlpha : 1f;
        _coinImage.color = coinColor;
    }

    public void ShowEmpty()
    {
        // 보상이 없는 칸은 금액을 비우고 재화 아이콘을 끈다.
        _amountText.text = string.Empty;
        _coinImage.gameObject.SetActive(false);

        // 강조와 받은 표시를 모두 끈다.
        SetMarks(false, false);
    }

    private void SetMarks(bool isClaimed, bool isReady)
    {
        // 받을 수 있는 오늘 칸만 강조, 노란 배경, 반짝임을 켜고 나머지 칸은 끈다. ReadyBg가 없는 칸(7일차)은 건너뛴다.
        _highlight.SetActive(isReady);
        if (_readyBg != null)
        {
            _readyBg.SetActive(isReady);
        }
        _sparkle.SetActive(isReady);

        // 받은 칸은 흰 배경 위에 어두운 덮개와 체크를 켜고, 받지 않은 칸은 끈다.
        _check.SetActive(isClaimed);
        _doneCover.SetActive(isClaimed);
        _checkIcon.SetActive(isClaimed);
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
