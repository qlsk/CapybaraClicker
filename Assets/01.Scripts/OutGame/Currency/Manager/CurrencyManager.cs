using System;
using UnityEngine;

// 골드와 젬 잔액을 들고 늘리거나 줄이는 재화 매니저.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    private readonly ICurrencyRepository _repository = new PlayerPrefsCurrencyRepository();

    public Currency Get(CurrencyType type) => _balances[(int)type];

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

    public void Add(Currency amount)
    {
        // 같은 종류의 잔액에 더하고 바뀌었음을 알린다.
        int index = (int)amount.Type;
        _balances[index] += amount;
        OnCurrencyChanged?.Invoke();
        Debug.Log($"{amount.Type}: {_balances[index]}");
    }

    public bool TrySpend(Currency cost)
    {
        // 잔액이 모자라면 빼지 않는다.
        int index = (int)cost.Type;
        if (_balances[index] < cost) return false;

        // 재화를 줄이고 바뀌었음을 알린다.
        _balances[index] -= cost;
        OnCurrencyChanged?.Invoke();
        return true;
    }

    public void Save()
    {
        // 모든 재화의 잔액을 저장소에 쓴다. 언제 부를지는 SaveManager가 정한다.
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _repository.Save(_balances[i]);
        }
    }
}
