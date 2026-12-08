using System;
using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 불러오는 저장소.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    // 계정마다 따로 저장하도록 모든 키 앞에 붙이는 말. 예: {이메일}_Currency_Gold
    private readonly string _keyPrefix;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일을 붙인 키 앞말을 만들어 둔다.
        _keyPrefix = $"{email}_Currency_";
    }

    public void Save(Currency currency)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않게 금액을 문자열로 바꿔 넣는다.
        PlayerPrefs.SetString(_keyPrefix + currency.Type, currency.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 강제 종료돼도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다.
        string saved = PlayerPrefs.GetString(_keyPrefix + type, "0");

        // 문자열을 double로 되돌린다. 읽을 수 없거나 재화로 쓸 수 없는 값이면 0으로 둔다.
        bool parsed = double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount);
        bool valid = parsed && amount >= 0 && !double.IsInfinity(amount);
        return new Currency(type, valid ? amount : 0);
    }
}
