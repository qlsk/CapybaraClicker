using TMPro;
using UnityEngine;

public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void OnEnable()
    {
        GameManager.Instance.OnCurrencyChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        GameManager.Instance.OnCurrencyChanged -= Refresh;
    }

    public void Refresh()
    {
        _goldText.text = GameManager.Instance.Gold.ToString("N0");
        _gemText.text = GameManager.Instance.Gem.ToString("N0");
    }
}
