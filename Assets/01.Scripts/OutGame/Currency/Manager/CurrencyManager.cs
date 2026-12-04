using System;
using UnityEngine;

// 골드와 젬 잔액을 들고 늘리거나 줄이는 재화 매니저.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    public event Action OnCurrencyChanged;

    private double _gold;
    private double _gem;

    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        // 골드를 늘린다.
        _gold += amount;
        OnCurrencyChanged?.Invoke();
        Debug.Log($"Gold: {_gold}");
    }

    public void AddGem(double amount)
    {
        // 젬을 늘린다.
        _gem += amount;
        OnCurrencyChanged?.Invoke();
        Debug.Log($"Gem: {_gem}");
    }

    public bool TrySpendGold(double amount)
    {
        // 잔액이 모자라면 빼지 않는다.
        if (_gold < amount) return false;

        // 골드를 줄이고 바뀌었음을 알린다.
        _gold -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public bool TrySpendGem(double amount)
    {
        // 잔액이 모자라면 빼지 않는다.
        if (_gem < amount) return false;

        // 젬을 줄이고 바뀌었음을 알린다.
        _gem -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
