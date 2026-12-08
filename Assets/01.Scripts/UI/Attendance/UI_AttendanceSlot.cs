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

    public void Show(AttendanceReward reward, Sprite icon, bool isClaimed)
    {
        // 보상이 없으면 칸을 채울 수 없다.
        if (reward == null) throw new ArgumentNullException(nameof(reward));

        // "+100 골드"처럼 금액과 재화 이름을 넣고, 재화 아이콘을 넣는다.
        _amountText.text = $"+{reward.Amount.ToFormattedString()} {GetCurrencyName(reward.Type)}";
        _coinImage.sprite = icon;

        // 받은 칸은 노란 강조와 체크를 켜고, 받지 않은 칸(오늘 칸 포함)은 모두 꺼서 흰색으로 둔다. ReadyBg가 없는 칸은 건너뛴다.
        _highlight.SetActive(isClaimed);
        if (_readyBg != null)
        {
            _readyBg.SetActive(isClaimed);
        }
        _check.SetActive(isClaimed);
        _checkIcon.SetActive(isClaimed);

        // 반짝임과 완료 덮개는 늘 끈다.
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
