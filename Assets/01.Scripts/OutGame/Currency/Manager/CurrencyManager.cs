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
    private readonly ICurrencyRepository _repository = new PlayerPrefsCurrencyRepository();

    public double Get(CurrencyType type) => _balances[(int)type];

    public event Action OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 저장된 잔액을 재화마다 불러온다.
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _balances[i] = _repository.Load((CurrencyType)i);
        }

        // 먼저 구독한 UI가 불러온 값으로 다시 그리도록 알린다.
        OnCurrencyChanged?.Invoke();
    }

    public void Add(CurrencyType type, double amount)
    {
        // 재화(type)를 늘리고 저장한 뒤 바뀌었음을 알린다.
        _balances[(int)type] += amount;
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke();
        Debug.Log($"{type}: {_balances[(int)type]}");
    }

    public bool TrySpend(CurrencyType type, double amount)
    {
        // 잔액이 모자라면 빼지 않는다.
        if (_balances[(int)type] < amount) return false;

        // 재화를 줄이고 저장한 뒤 바뀌었음을 알린다.
        _balances[(int)type] -= amount;
        _repository.Save(type, _balances[(int)type]);
        OnCurrencyChanged?.Invoke();
        return true;
    }
}
