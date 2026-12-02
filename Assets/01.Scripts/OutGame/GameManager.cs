using UnityEngine;

// 재화와 클릭·자동 파워를 들고 있는 게임 매니저.
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

    public void AddGold(double amount)
    {
        // 골드를 늘린다.
        _gold += amount;

        Debug.Log($"Gold: {_gold}");
    }

    public void AddGem(double amount)
    {
        // 젬을 늘린다.
        _gem += amount;
    }
}
