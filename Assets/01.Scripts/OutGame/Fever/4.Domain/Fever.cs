// 피버 게이지의 충전 횟수와 남은 피버 시간을 들고 충전·피버 시작 규칙을 지키는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    public Fever(FeverSpec spec)
    {
        // 기획 값을 들고 충전 0, 피버 아님으로 시작한다.
        _spec = spec;
        ChargeCount = 0;
        RemainingTime = 0f;
    }

    public int ChargeCount { get; private set; }

    // 충전 횟수 ÷ 필요 누름 수. 0~1.
    public float ChargeRatio => (float)ChargeCount / _spec.RequiredClicks;

    // 충전 비율 × 100을 버림한 정수. 부동소수 오차가 없도록 정수로 계산한다.
    public int ChargePercent => ChargeCount * 100 / _spec.RequiredClicks;

    // 피버가 끝날 때까지 남은 초. 피버가 아니면 0.
    public float RemainingTime { get; private set; }

    // 남은 피버 시간이 있으면 피버 중이다.
    public bool IsActive => RemainingTime > 0f;

    // 피버 중이면 피버 배율, 아니면 1.
    public double DamageMultiplier => IsActive ? _spec.Multiplier : 1;

    public void Charge()
    {
        // 피버 중에는 충전 횟수와 남은 시간을 바꾸지 않는다.
        if (IsActive) return;

        // 충전 횟수를 1 늘리되 필요 누름 수를 넘지 않는다.
        if (ChargeCount < _spec.RequiredClicks) ChargeCount++;

        // 필요 누름 수에 닿으면 피버를 시작한다.
        if (ChargeCount >= _spec.RequiredClicks) RemainingTime = _spec.Duration;
    }
}
