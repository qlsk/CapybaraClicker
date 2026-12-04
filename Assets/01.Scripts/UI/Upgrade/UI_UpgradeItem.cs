using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_UpgradeItem : MonoBehaviour
{
    [SerializeField] private UpgradeType _upgradeType;
    [SerializeField] private TextMeshProUGUI _levelText;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _costText;
    [SerializeField] private Button _buyButton;

    private PurchaseUpgradeUseCase _purchaseUpgradeUseCase;

    private void Start()
    {
        _purchaseUpgradeUseCase = new PurchaseUpgradeUseCase();

        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        Refresh(UpgradeManager.Instance.Get(_upgradeType));

        CurrencyManager.Instance.OnCurrencyChanged += OnCurrencyChanged;

        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
    }

    private void OnCurrencyChanged()
    {
        // 재화가 바뀌면 살 수 있는지가 달라지므로 이 줄의 업그레이드로 다시 그린다.
        Refresh(UpgradeManager.Instance.Get(_upgradeType));
    }

    private void OnUpgradeChanged(IReadOnlyUpgrade upgrade)
    {
        // 이 줄의 종류가 아니면 다시 그리지 않는다.
        if (upgrade.Type != _upgradeType) return;

        // 바뀐 업그레이드로 다시 그린다.
        Refresh(upgrade);
    }

    private void Refresh(IReadOnlyUpgrade upgrade)
    {
        _levelText.text = $"Lv.{upgrade.Level}";

        _nameText.text = upgrade.Spec.Name;

        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        _costText.text = upgrade.IsMaxLevel ? "Max" : upgrade.Cost.ToFormattedString();

        _buyButton.interactable = _purchaseUpgradeUseCase.CanExecute(_upgradeType);
    }

    private void OnBuyButtonClicked()
    {
        Debug.Log("구매 버튼 클릭");
        _purchaseUpgradeUseCase.Execute(_upgradeType);
    }
}
