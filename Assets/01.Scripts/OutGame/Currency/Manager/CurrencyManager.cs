using System;
using UnityEngine;

public enum CurrencyType
{
    Gold,
    Gem,

    Count
}

// 골드와 젬 잔액을 들고 늘리거나 줄이는 재화 매니저.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    public double Get(CurrencyType type) => _balances[(int)type];

    public event Action OnCurrencyChanged;

    public void Add(CurrencyType type, double amount)
    {
        // 재화(type)를 늘린다.
        _balances[(int)type] += amount;
        OnCurrencyChanged?.Invoke();
        Debug.Log($"{type}: {_balances[(int)type]}");
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 잔액이 모자라면 빼지 않는다.
        if (_balances[(int)type] < amount) return false;

        // 골드를 줄이고 바뀌었음을 알린다.
        _balances[(int)type] -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
