using System;
using UnityEngine;

// 업그레이드 한 줄의 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class UpgradeSpec
{
    [SerializeField] private UpgradeType _type;
    [SerializeField] private string _name;
    [SerializeField] private string _descriptionFormat = "{0}";
    [SerializeField] private CurrencyType _costCurrencyType = CurrencyType.Gold;
    [SerializeField] private double _baseCost = 10;
    [SerializeField] private double _costGrowthRate = 1.15;
    [SerializeField] private double _effectPerLevel = 1;
    [SerializeField] private int _maxLevel = 100;

    // Inspector와 직렬화가 쓰는 기본 생성자. 필드 기본값을 그대로 둔다.
    public UpgradeSpec()
    {
    }

    // 서버에서 받은 값으로 한 줄을 만든다.
    public UpgradeSpec(UpgradeType type, string name, string descriptionFormat, CurrencyType costCurrencyType,
        double baseCost, double costGrowthRate, double effectPerLevel, int maxLevel)
    {
        _type = type;
        _name = name;
        _descriptionFormat = descriptionFormat;
        _costCurrencyType = costCurrencyType;
        _baseCost = baseCost;
        _costGrowthRate = costGrowthRate;
        _effectPerLevel = effectPerLevel;
        _maxLevel = maxLevel;
    }

    public UpgradeType Type => _type;

    public string Name => _name;

    public string DescriptionFormat => _descriptionFormat;

    public CurrencyType CostCurrencyType => _costCurrencyType;

    public double BaseCost => _baseCost;

    public double CostGrowthRate => _costGrowthRate;

    public double EffectPerLevel => _effectPerLevel;

    public int MaxLevel => _maxLevel;
}
