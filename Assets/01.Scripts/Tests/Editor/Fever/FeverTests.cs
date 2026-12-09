using System;
using NUnit.Framework;

// 피버 게이지가 직접 누름마다 차고, 가득 차면 피버가 시작되어 배율이 바뀌는지 확인하는 테스트.
public class FeverTests
{
    private static FeverSpec DefaultSpec() => new FeverSpec(50, 7f, 2);

    [Test]
    public void 새_피버는_충전_0_비율_0_퍼센트_0이다()
    {
        // 준비: 50·7·2 기획 값으로 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 확인: 충전 횟수, 비율, 퍼센트가 모두 0이다.
        Assert.That(fever.ChargeCount, Is.EqualTo(0));
        Assert.That(fever.ChargeRatio, Is.EqualTo(0f));
        Assert.That(fever.ChargePercent, Is.EqualTo(0));
    }

    [Test]
    public void 한_번_충전하면_충전_1_비율_0_02_퍼센트_2다()
    {
        // 준비: 필요 누름 수 50인 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행: 1번 충전한다.
        fever.Charge();

        // 확인: 충전 1, 비율 0.02, 퍼센트 2다.
        Assert.That(fever.ChargeCount, Is.EqualTo(1));
        Assert.That(fever.ChargeRatio, Is.EqualTo(0.02f).Within(0.0001f));
        Assert.That(fever.ChargePercent, Is.EqualTo(2));
    }

    [Test]
    public void 마흔아홉_번_충전하면_퍼센트_98이다()
    {
        // 준비: 필요 누름 수 50인 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행: 49번 충전한다.
        for (int i = 0; i < 49; i++) fever.Charge();

        // 확인: 퍼센트 98이다.
        Assert.That(fever.ChargePercent, Is.EqualTo(98));
    }

    [Test]
    public void 예순_번_충전해도_충전_50_퍼센트_100에서_멈춘다()
    {
        // 준비: 필요 누름 수 50인 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행: 60번 충전한다.
        for (int i = 0; i < 60; i++) fever.Charge();

        // 확인: 필요 누름 수를 넘지 않는다.
        Assert.That(fever.ChargeCount, Is.EqualTo(50));
        Assert.That(fever.ChargePercent, Is.EqualTo(100));
    }

    [Test]
    public void 필요_누름_수_30에서_한_번_충전하면_퍼센트_3이다()
    {
        // 준비: 필요 누름 수 30인 피버를 만든다.
        Fever fever = new Fever(new FeverSpec(30, 7f, 2));

        // 실행: 1번 충전한다.
        fever.Charge();

        // 확인: 3.33을 버린 3이다.
        Assert.That(fever.ChargePercent, Is.EqualTo(3));
    }

    [Test]
    public void 새_피버는_피버_중이_아니고_남은_시간_0_배율_1이다()
    {
        // 준비: 50·7·2 기획 값으로 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 확인: 피버 중이 아니고 남은 시간 0, 대미지 배율 1이다.
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void 마흔아홉_번_충전하면_피버_중이_아니고_배율_1이다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행: 49번 충전한다.
        for (int i = 0; i < 49; i++) fever.Charge();

        // 확인: 아직 피버가 아니고 배율 1이다.
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void 쉰_번_충전하면_피버_중이고_퍼센트_100_남은_시간_7_배율_2다()
    {
        // 준비: 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행: 50번 충전한다.
        for (int i = 0; i < 50; i++) fever.Charge();

        // 확인: 피버가 시작되어 퍼센트 100, 남은 시간 7, 배율 2다.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.ChargePercent, Is.EqualTo(100));
        Assert.That(fever.RemainingTime, Is.EqualTo(7f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2));
    }

    [Test]
    public void 피버_중에_한_번_더_충전해도_충전_50_남은_시간_7_그대로다()
    {
        // 준비: 50번 충전해 피버 중인 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();

        // 실행: 1번 더 충전한다.
        fever.Charge();

        // 확인: 충전 횟수와 남은 시간이 그대로다.
        Assert.That(fever.ChargeCount, Is.EqualTo(50));
        Assert.That(fever.RemainingTime, Is.EqualTo(7f));
    }

    [Test]
    public void 피버_시작_후_6_9초가_지나면_아직_피버_중이고_배율_2다()
    {
        // 준비: 50번 충전해 피버 중인 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();

        // 실행: 6.9초가 지난다.
        fever.Tick(6.9f);

        // 확인: 아직 피버 중이고 배율 2다.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2));
    }

    [Test]
    public void 피버_시작_후_7초가_지나면_피버가_끝나고_충전_0_퍼센트_0_남은_시간_0_배율_1이다()
    {
        // 준비: 50번 충전해 피버 중인 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();

        // 실행: 7초가 지난다.
        fever.Tick(7f);

        // 확인: 피버가 끝나고 게이지가 비었다.
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargeCount, Is.EqualTo(0));
        Assert.That(fever.ChargePercent, Is.EqualTo(0));
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1));
    }

    [Test]
    public void 피버_중_한_번에_10초가_지나면_피버가_끝나고_충전_0_남은_시간_0이다()
    {
        // 준비: 50번 충전해 피버 중인 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();

        // 실행: 한 번에 10초가 지난다.
        fever.Tick(10f);

        // 확인: 피버가 끝나고, 넘친 3초는 버려 남은 시간이 0이다.
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.ChargeCount, Is.EqualTo(0));
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    [Test]
    public void 피버가_아닐_때_5초가_지나도_충전_20_남은_시간_0_그대로다()
    {
        // 준비: 20번 충전해 피버가 아닌 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 20; i++) fever.Charge();

        // 실행: 5초가 지난다.
        fever.Tick(5f);

        // 확인: 아무것도 바뀌지 않는다.
        Assert.That(fever.ChargeCount, Is.EqualTo(20));
        Assert.That(fever.RemainingTime, Is.EqualTo(0f));
    }

    [Test]
    public void 피버가_끝난_뒤_다시_50번_충전하면_다시_피버_중이고_남은_시간_7이다()
    {
        // 준비: 피버를 시작해 7초를 지나 끝낸다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();
        fever.Tick(7f);

        // 실행: 다시 50번 충전한다.
        for (int i = 0; i < 50; i++) fever.Charge();

        // 확인: 다시 피버 중이고 남은 시간 7이다.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingTime, Is.EqualTo(7f));
    }

    [Test]
    public void 필요_누름_수_0으로_만들면_ArgumentException을_던진다()
    {
        // 준비: 필요 누름 수 0, 지속 시간 7, 배율 2인 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(0, 7f, 2);

        // 실행과 확인: 피버를 만들면 ArgumentException이 난다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 지속_시간_0으로_만들면_ArgumentException을_던진다()
    {
        // 준비: 필요 누름 수 50, 지속 시간 0, 배율 2인 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(50, 0f, 2);

        // 실행과 확인: 피버를 만들면 ArgumentException이 난다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 배율_0_5로_만들면_ArgumentException을_던진다()
    {
        // 준비: 필요 누름 수 50, 지속 시간 7, 배율 0.5인 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(50, 7f, 0.5);

        // 실행과 확인: 피버를 만들면 ArgumentException이 난다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 필요_누름_수_1_지속_시간_0_1_배율_1이면_예외_없이_만들어진다()
    {
        // 준비: 조건의 경계인 1·0.1·1 기획 값을 만든다.
        FeverSpec spec = new FeverSpec(1, 0.1f, 1);

        // 실행과 확인: 예외 없이 만들어진다.
        Assert.DoesNotThrow(() => new Fever(spec));
    }

    [Test]
    public void 새_Fever는_남은_시간_비율이_0이다()
    {
        // 준비: 기본 기획 값으로 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행과 확인: 아무것도 하지 않으면 남은 시간 비율 0이다.
        Assert.That(fever.RemainingRatio, Is.EqualTo(0f));
    }

    [Test]
    public void 피버가_시작되면_남은_시간_비율이_1이다()
    {
        // 준비: 기본 기획 값으로 새 피버를 만든다.
        Fever fever = new Fever(DefaultSpec());

        // 실행: 50번 충전한다.
        for (int i = 0; i < 50; i++) fever.Charge();

        // 확인: 남은 시간 비율 1이다.
        Assert.That(fever.RemainingRatio, Is.EqualTo(1f));
    }

    [Test]
    public void 피버_중_3_5초가_지나면_남은_시간_비율이_0_5다()
    {
        // 준비: 50번 충전해 피버 중으로 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();

        // 실행: 3.5초가 지난다.
        fever.Tick(3.5f);

        // 확인: 남은 시간 비율 0.5다.
        Assert.That(fever.RemainingRatio, Is.EqualTo(0.5f).Within(0.0001f));
    }

    [Test]
    public void 피버_중_7초가_지나면_남은_시간_비율이_0이다()
    {
        // 준비: 50번 충전해 피버 중으로 만든다.
        Fever fever = new Fever(DefaultSpec());
        for (int i = 0; i < 50; i++) fever.Charge();

        // 실행: 7초가 지난다.
        fever.Tick(7f);

        // 확인: 남은 시간 비율 0이다.
        Assert.That(fever.RemainingRatio, Is.EqualTo(0f));
    }
}
