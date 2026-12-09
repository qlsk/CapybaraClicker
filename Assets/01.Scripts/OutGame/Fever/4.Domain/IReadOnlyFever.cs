// 피버 상태를 읽기만 하는 인터페이스. 바깥은 이 인터페이스로만 피버를 본다.
public interface IReadOnlyFever
{
    int ChargeCount { get; }
    float ChargeRatio { get; }
    int ChargePercent { get; }
    float RemainingTime { get; }
    float RemainingRatio { get; }
    bool IsActive { get; }
    double DamageMultiplier { get; }
}
