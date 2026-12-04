// 재화 잔액을 저장하고 불러오는 저장소.
public interface ICurrencyRepository
{
    void Save(CurrencyType type, double amount);
    double Load(CurrencyType type);
}
