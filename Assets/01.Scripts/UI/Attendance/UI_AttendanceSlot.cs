using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 창의 칸 하나. 보상 금액과 재화 아이콘을 보여 준다.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _checkIcon;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;
    [SerializeField] private GameObject _sparkle;

    public void Show(AttendanceReward reward, Sprite icon)
    {
        // 보상이 없으면 칸을 채울 수 없다.
        if (reward == null) throw new ArgumentNullException(nameof(reward));

        // "+100 골드"처럼 금액과 재화 이름을 넣고, 재화 아이콘을 넣는다.
        _amountText.text = $"+{reward.Amount.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        _coinImage.sprite = icon;

        // 받음·오늘 표시는 아직 없으므로 상태 오브젝트를 모두 끈다. ReadyBg가 없는 칸은 건너뛴다.
        _checkIcon.SetActive(false);
        _doneCover.SetActive(false);
        _highlight.SetActive(false);
        if (_readyBg != null) _readyBg.SetActive(false);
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
