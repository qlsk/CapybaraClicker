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

    private void Start()
    {
        _buyButton.onClick.AddListener(OnBuyButtonClicked);

        Refresh(UpgradeManager.Instance.Get(_upgradeType));

        UpgradeManager.Instance.OnUpgradeChanged += OnUpgradeChanged;
    }

    private void OnUpgradeChanged(Upgrade upgrade)
    {
        // 이 줄의 종류가 아니면 다시 그리지 않는다.
        if (upgrade.Type != _upgradeType) return;

        // 바뀐 업그레이드로 다시 그린다.
        Refresh(upgrade);
    }

    private void Refresh(Upgrade upgrade)
    {
        _levelText.text = $"Lv.{upgrade.Level}";

        _nameText.text = upgrade.Spec.Name;

        _descriptionText.text = string.Format(upgrade.Spec.DescriptionFormat, upgrade.Effect.ToFormattedString());

        _costText.text = upgrade.IsMaxLevel ? "Max" : upgrade.Cost.ToFormattedString();
    }

    private void OnBuyButtonClicked()
    {
    }
}
