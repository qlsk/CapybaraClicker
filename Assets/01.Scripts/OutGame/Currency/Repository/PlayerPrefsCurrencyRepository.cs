using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 문자열로 저장하고 불러오는 저장소.
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(Currency currency)
    {
        // PlayerPrefs에는 double이 없으므로 정밀도를 잃지 않게 금액을 문자열로 바꿔 넣는다.
        PlayerPrefs.SetString(KeyPrefix + currency.Type, currency.Amount.ToString("R", CultureInfo.InvariantCulture));

        // 앱이 강제 종료돼도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 없으면 0으로 시작한다.
        string saved = PlayerPrefs.GetString(KeyPrefix + type, "0");

        // 문자열을 double로 되돌린다. 읽을 수 없거나 재화로 쓸 수 없는 값이면 0으로 둔다.
        bool parsed = double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount);
        bool valid = parsed && amount >= 0 && !double.IsInfinity(amount);
        return new Currency(type, valid ? amount : 0);
    }
}
