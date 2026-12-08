using System;
using NUnit.Framework;

// 업그레이드 엔티티가 비용·효과·레벨 규칙대로 움직이는지 확인하는 테스트.
public class UpgradeTests
{
    private const double Tolerance = 1e-9;

    [Test]
    public void 레벨이_0이면_비용은_기본_비용이다()
    {
        // 준비: 기본 기획 값으로 레벨 0 업그레이드를 만든다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, 0);

        // 실행: 비용을 읽는다.
        double cost = upgrade.Cost.Amount;

        // 확인: 기본 비용과 같아야 한다.
        Assert.That(cost, Is.EqualTo(spec.BaseCost));
    }

    [Test]
    public void 레벨이_하나_오르면_비용에_비용_증가율이_곱해진다()
    {
        // 준비: 레벨 3 업그레이드를 만들고 지금 비용을 적어 둔다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, 3);
        double costBefore = upgrade.Cost.Amount;

        // 실행: 레벨을 하나 올린다.
        upgrade.TryLevelUp();

        // 확인: 비용이 이전 비용 × 비용 증가율이어야 한다.
        Assert.That(upgrade.Cost.Amount, Is.EqualTo(costBefore * spec.CostGrowthRate).Within(Tolerance));
    }

    [Test]
    public void 효과는_레벨당_효과에_레벨을_곱한_값이다()
    {
        // 준비: 레벨 5 업그레이드를 만든다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, 5);

        // 실행: 효과를 읽는다.
        double effect = upgrade.Effect;

        // 확인: 레벨당 효과 × 레벨이어야 한다.
        Assert.That(effect, Is.EqualTo(spec.EffectPerLevel * 5).Within(Tolerance));
    }

    [Test]
    public void 최대_레벨이면_레벨이_오르지_않는다()
    {
        // 준비: 최대 레벨 업그레이드를 만든다.
        UpgradeSpec spec = new UpgradeSpec();
        Upgrade upgrade = new Upgrade(spec, spec.MaxLevel);

        // 실행: 레벨을 올려 본다.
        upgrade.TryLevelUp();

        // 확인: 레벨이 최대 레벨 그대로여야 한다.
        Assert.That(upgrade.Level, Is.EqualTo(spec.MaxLevel));
    }

    [Test]
    public void 레벨이_0보다_작으면_만들_수_없다()
    {
        // 준비: 기본 기획 값을 만든다.
        UpgradeSpec spec = new UpgradeSpec();

        // 실행과 확인: 레벨 -1로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec, -1));
    }

    [Test]
    public void 레벨이_최대_레벨보다_크면_만들_수_없다()
    {
        // 준비: 기본 기획 값을 만든다.
        UpgradeSpec spec = new UpgradeSpec();

        // 실행과 확인: 최대 레벨 + 1로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Upgrade(spec, spec.MaxLevel + 1));
    }
}
