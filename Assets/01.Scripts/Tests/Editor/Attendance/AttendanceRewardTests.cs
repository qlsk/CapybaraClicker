using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

// 출석 보상 기획 값과 보상 표가 재화 종류·금액을 맞게 들고 Currency로 바꾸는지 확인하는 테스트.
public class AttendanceRewardTests
{
    // ===== AttendanceReward =====

    [Test]
    public void 젬_100으로_만들면_Type은_CurrencyTypeGem_Amount는_100이다()
    {
        // 준비와 실행: 젬 100으로 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gem, 100);

        // 확인: 종류는 젬, 금액은 100이어야 한다.
        Assert.That(reward.Type, Is.EqualTo(CurrencyType.Gem));
        Assert.That(reward.Amount, Is.EqualTo(100));
    }

    [Test]
    public void 젬_100인_보상이면_종류가_젬이고_금액이_100인_Currency를_돌려준다()
    {
        // 준비: 젬 100인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gem, 100);

        // 실행: Currency 값으로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 종류가 젬이고 금액이 100이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void 골드_100인_보상이면_종류가_골드이고_금액이_100인_Currency를_돌려준다()
    {
        // 준비: 골드 100인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gold, 100);

        // 실행: Currency 값으로 바꾼다.
        Currency currency = reward.ToCurrency();

        // 확인: 종류가 골드이고 금액이 100이어야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
    }

    [Test]
    public void 인자_없이_만들면_Type은_CurrencyTypeGold_Amount는_100이다()
    {
        // 준비: 인자 없이 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward();

        // 실행: 종류와 금액을 읽는다.
        CurrencyType type = reward.Type;
        double amount = reward.Amount;

        // 확인: 기본값인 골드 100이어야 한다.
        Assert.That(type, Is.EqualTo(CurrencyType.Gold));
        Assert.That(amount, Is.EqualTo(100));
    }

    [Test]
    public void 골드_0인_보상이면_예외_없이_금액이_0인_골드_Currency를_돌려준다()
    {
        // 준비: 골드 0인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gold, 0);
        Currency currency = default;

        // 실행: Currency 값으로 바꾼다. 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => currency = reward.ToCurrency());

        // 확인: 금액이 0인 골드여야 한다.
        Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gold, 0)));
    }

    [Test]
    public void 금액_음수_1로_만들면_예외_없이_만들어지고_Amount는_음수_1이다()
    {
        // 준비와 실행: 금액 -1로 출석 보상을 만든다. 생성자는 값을 검사하지 않으므로 예외가 나지 않아야 한다.
        AttendanceReward reward = null;
        Assert.DoesNotThrow(() => reward = new AttendanceReward(CurrencyType.Gold, -1));

        // 확인: 넣은 금액 -1이 그대로 남아야 한다.
        Assert.That(reward.Amount, Is.EqualTo(-1));
    }

    [Test]
    public void 금액이_음수_1이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 -1인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gold, -1);

        // 실행과 확인: Currency로 바꾸면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 금액이_NaN이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 NaN인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gold, double.NaN);

        // 실행과 확인: Currency로 바꾸면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 금액이_양의_무한대이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 금액이 양의 무한대인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Gold, double.PositiveInfinity);

        // 실행과 확인: Currency로 바꾸면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    [Test]
    public void 종류가_CurrencyTypeCount이면_ArgumentOutOfRangeException을_던진다()
    {
        // 준비: 종류가 정의되지 않은 값(Count)인 출석 보상을 만든다.
        AttendanceReward reward = new AttendanceReward(CurrencyType.Count, 100);

        // 실행과 확인: Currency로 바꾸면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => reward.ToCurrency());
    }

    // ===== AttendanceRewardTableSO =====

    [Test]
    public void CreateInstance로_새로_만든_표는_칸이_0개다()
    {
        // 준비: 보상 표를 새로 만든다.
        AttendanceRewardTableSO table = ScriptableObject.CreateInstance<AttendanceRewardTableSO>();

        try
        {
            // 실행: 보상 목록을 읽는다.
            IReadOnlyList<AttendanceReward> rewards = table.Rewards;

            // 확인: 칸이 하나도 없어야 한다.
            Assert.That(rewards.Count, Is.EqualTo(0));
        }
        finally
        {
            // 정리: 만든 표를 지운다.
            Object.DestroyImmediate(table);
        }
    }
}
