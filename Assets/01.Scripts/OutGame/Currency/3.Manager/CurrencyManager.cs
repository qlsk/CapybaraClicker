using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 골드와 젬 잔액을 들고 늘리거나 줄이는 재화 매니저.
public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly Currency[] _balances = new Currency[(int)CurrencyType.Count];
    // 로그인한 이메일이 없을 때 돌아갈 씬 이름.
    private const string LoginSceneName = "LoginScene";

    // 로그인한 계정의 저장소. 로그인한 이메일이 없으면 만들지 않아 null이다.
    private ICurrencyRepository _repository;

    public Currency Get(CurrencyType type) => _balances[(int)type];

    public event Action OnCurrencyChanged;

    protected override void OnAwake()
    {
        // 로그인한 이메일을 가져온다. LoginScene을 거치지 않았으면 AccountManager가 없다.
        AccountManager accountManager = AccountManager.Instance;
        string email = accountManager != null ? accountManager.Email : null;

        // 이메일이 없으면 경고를 남기고 LoginScene을 연다. 씬이 바뀌기 전까지 읽혀도 되게 잔액을 0으로 채운다.
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"[{nameof(CurrencyManager)}] 로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            for (int i = 0; i < (int)CurrencyType.Count; i++)
            {
                _balances[i] = new Currency((CurrencyType)i, 0);
            }

            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 그 계정의 저장소를 만든다.
        _repository = PlayerDataManager.Instance.CurrencyRepository;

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
        // 로그인한 계정의 저장소가 없으면 어디에도 쓰지 않는다.
        if (_repository == null) return;

        // 모든 재화의 잔액을 저장소에 쓴다. 언제 부를지는 SaveManager가 정한다.
        for (int i = 0; i < (int)CurrencyType.Count; i++)
        {
            _repository.Save(_balances[i]);
        }
    }
}
