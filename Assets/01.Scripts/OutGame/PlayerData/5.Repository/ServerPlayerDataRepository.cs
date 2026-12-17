using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public class ServerPlayerDataRepository : ICurrencyRepository, IUpgradeRepository
{
    private PlayerData _data = new PlayerData();

    private string _token;
    public ServerPlayerDataRepository(string token)
    {
        _token = token;
    }

    public async UniTask LoadAsync()
    {
        // 서버에 저장한 진행 데이터를 읽는다.
        ServerResponse response = await ServerApi.GetAsync("/player", _token);

        // 불러오기에 실패하면 게임을 시작하지 않는다.
        if (!response.IsSuccess)
        {
            throw new InvalidOperationException($"진행 데이터를 불러오지 못했습니다. ({response.StatusCode})");
        }

        _data = JsonConvert.DeserializeObject<PlayerData>(response.Body);
    }

    public async UniTask SendAsync()
    {
        string json = JsonConvert.SerializeObject(_data);
        ServerResponse response = await ServerApi.PostAsync("/player", json, _token);
        if (!response.IsSuccess)
        {
            Debug.LogWarning($"진행 데이터를 저장하지 못했습니다. ({response.StatusCode})");
        }
    }

    public Currency Load(CurrencyType type)
    {
        return new Currency(type, _data.currencies.GetValueOrDefault(type));
    }

    public void Save(Currency currency)
    {
        // 메모리의 진행 데이터만 바꾼다. 서버로 보내는 일은 PlayerDataManager가 한 번에 한다.
        _data.currencies[currency.Type] = currency.Amount;
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        // 처음 구매하는 종류는 0레벨부터 시작한다.
        int level = _data.upgrades.GetValueOrDefault(spec.Type);
        level = Math.Clamp(level, 0, spec.MaxLevel);
        return new Upgrade(spec, level);
    }

    public void Save(Upgrade upgrade)
    {
        // 메모리의 진행 데이터만 바꾼다. 서버로 보내는 일은 PlayerDataManager가 한 번에 한다.
        _data.upgrades[upgrade.Type] = upgrade.Level;
    }
}
