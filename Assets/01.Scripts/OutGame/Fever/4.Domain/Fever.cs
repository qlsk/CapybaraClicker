// 피버 게이지의 충전 횟수를 들고 충전 규칙을 지키는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;

    public Fever(FeverSpec spec)
    {
        // 기획 값을 들고 충전 0에서 시작한다.
        _spec = spec;
        ChargeCount = 0;
    }

    public int ChargeCount { get; private set; }

    // 충전 횟수 ÷ 필요 누름 수. 0~1.
    public float ChargeRatio => (float)ChargeCount / _spec.RequiredClicks;

    // 충전 비율 × 100을 버림한 정수. 부동소수 오차가 없도록 정수로 계산한다.
    public int ChargePercent => ChargeCount * 100 / _spec.RequiredClicks;

    public void Charge()
    {
        // 이미 가득 찼으면 더 늘리지 않는다.
        if (ChargeCount >= _spec.RequiredClicks) return;

        // 충전 횟수를 1 늘린다.
        ChargeCount++;
    }
}
