using System;
using NUnit.Framework;

// 재화 값 객체가 금액·종류 규칙대로 만들어지고 계산되는지 확인하는 테스트.
public class CurrencyTests
{
    [Test]
    public void 금액이_음수이면_만들_수_없다()
    {
        // 실행과 확인: 음수 금액으로 만들면 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Currency(CurrencyType.Gold, -1));
    }

    [Test]
    public void 같은_종류끼리_더하면_금액이_더해진다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 20);

        // 실행: 더한다.
        Currency result = left + right;

        // 확인: 금액이 더해져야 한다.
        Assert.That(result.Amount, Is.EqualTo(50));
    }

    [Test]
    public void 같은_종류끼리_빼면_금액이_빠진다()
    {
        // 준비: 같은 종류의 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 30);
        Currency right = new Currency(CurrencyType.Gold, 20);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 금액이 빠져야 한다.
        Assert.That(result.Amount, Is.EqualTo(10));
    }

    [Test]
    public void 빼서_0보다_작아지면_0에서_멈춘다()
    {
        // 준비: 빼는 쪽이 더 큰 재화 둘을 만든다.
        Currency left = new Currency(CurrencyType.Gold, 10);
        Currency right = new Currency(CurrencyType.Gold, 30);

        // 실행: 뺀다.
        Currency result = left - right;

        // 확인: 음수가 아니라 0이어야 한다.
        Assert.That(result.Amount, Is.EqualTo(0));
    }

    [Test]
    public void 종류가_다르면_더할_수_없다()
    {
        // 준비: 종류가 다른 재화 둘을 만든다.
        Currency gold = new Currency(CurrencyType.Gold, 10);
        Currency gem = new Currency(CurrencyType.Gem, 10);

        // 실행과 확인: 더하면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => _ = gold + gem);
    }

    [Test]
    public void 종류와_금액이_같으면_같은_값이다()
    {
        // 준비: 종류와 금액이 같은 재화를 따로 둘 만든다.
        Currency first = new Currency(CurrencyType.Gem, 7);
        Currency second = new Currency(CurrencyType.Gem, 7);

        // 실행과 확인: 같은 값이어야 한다.
        Assert.That(first, Is.EqualTo(second));
    }
}
