using System;

// 피버 게이지의 충전 횟수와 남은 피버 시간을 들고 충전·피버 시작·끝 규칙을 지키는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    public Fever(FeverSpec spec)
    {
        // 필요 누름 수는 1 이상이어야 한다.
        if (spec.RequiredClicks < 1)
        {
            throw new ArgumentException($"피버 필요 누름 수가 {spec.RequiredClicks}입니다. 1 이상이어야 합니다.", nameof(spec));
        }

        // 지속 시간은 0보다 커야 한다.
        if (!(spec.Duration > 0f))
        {
            throw new ArgumentException($"피버 지속 시간이 {spec.Duration}입니다. 0보다 커야 합니다.", nameof(spec));
        }

        // 배율은 1 이상이어야 한다.
        if (!(spec.Multiplier >= 1))
        {
            throw new ArgumentException($"피버 배율이 {spec.Multiplier}입니다. 1 이상이어야 합니다.", nameof(spec));
        }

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
    // 남은 피버 시간 ÷ 피버 지속 시간. 0~1. 피버가 아니면 남은 시간이 0이라 0이다.
    public float RemainingRatio => RemainingTime / _spec.Duration;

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

    public void Tick(float deltaTime)
    {
        // 피버가 아니면 아무것도 하지 않는다.
        if (!IsActive) return;

        // 지난 시간만큼 남은 피버 시간을 줄인다.
        RemainingTime -= deltaTime;

        // 아직 남았으면 피버를 이어 간다.
        if (RemainingTime > 0f) return;

        // 다 지났으면 넘친 시간은 버리고 피버를 끝낸 뒤 게이지를 비운다.
        RemainingTime = 0f;
        ChargeCount = 0;
    }
}
