using TMPro;
using UnityEngine;

// 상단 골드·젬 칸에 CurrencyManager의 잔액을 표시한다.
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void OnEnable()
    {
        // 재화가 바뀔 때마다 다시 그리도록 구독하고 지금 값을 바로 표시한다.
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        // 씬이 내려갈 때는 CurrencyManager가 먼저 파괴됐을 수 있으므로 있을 때만 구독을 해제한다.
        CurrencyManager currencyManager = CurrencyManager.Instance;
        if (currencyManager != null) currencyManager.OnCurrencyChanged -= Refresh;
    }

    public void Refresh()
    {
        // 골드와 젬 잔액을 읽어 글자로 바꾼다.
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToFormattedString();
    }
}
