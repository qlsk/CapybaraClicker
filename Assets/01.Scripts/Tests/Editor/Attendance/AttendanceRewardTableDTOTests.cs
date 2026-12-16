using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// 서버가 보낸 출석 보상 표 JSON을 DTO로 읽고 출석 보상 목록으로 맞게 바꾸는지 확인하는 테스트.
public class AttendanceRewardTableDTOTests
{
    [Test]
    public void 서버_JSON을_읽어_바꾸면_일차별_종류와_금액이_그대로인_7칸이다()
    {
        // 준비: 서버가 보내는 모양의 JSON을 DTO로 읽는다.
        string json = "{\"rewards\":["
            + "{\"day\":1,\"type\":\"Gem\",\"amount\":999},"
            + "{\"day\":2,\"type\":\"Gold\",\"amount\":100},"
            + "{\"day\":3,\"type\":\"Gem\",\"amount\":3000},"
            + "{\"day\":4,\"type\":\"Gold\",\"amount\":400},"
            + "{\"day\":5,\"type\":\"Gem\",\"amount\":5000},"
            + "{\"day\":6,\"type\":\"Gold\",\"amount\":600},"
            + "{\"day\":7,\"type\":\"Gem\",\"amount\":70000}]}";
        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(json);

        // 실행: 출석 보상 목록으로 바꾼다.
        List<AttendanceReward> rewards = table.ToRewards();

        // 확인: 7칸이고 일차마다 종류와 금액이 JSON과 같아야 한다.
        Assert.That(rewards.Count, Is.EqualTo(7));
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 999)));
        Assert.That(rewards[1].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 100)));
        Assert.That(rewards[6].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 70000)));
    }

    [Test]
    public void 일차_순서가_섞여_와도_1일차부터_차례로_바꾼다()
    {
        // 준비: 3일차, 1일차, 2일차 순서로 온 표를 만든다.
        AttendanceRewardTableDTO table = new AttendanceRewardTableDTO
        {
            rewards = new List<AttendanceRewardDTO>
            {
                new AttendanceRewardDTO { day = 3, type = "Gem", amount = 30 },
                new AttendanceRewardDTO { day = 1, type = "Gold", amount = 10 },
                new AttendanceRewardDTO { day = 2, type = "Gem", amount = 20 },
            },
        };

        // 실행: 출석 보상 목록으로 바꾼다.
        List<AttendanceReward> rewards = table.ToRewards();

        // 확인: 1일차, 2일차, 3일차 순서여야 한다.
        Assert.That(rewards[0].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gold, 10)));
        Assert.That(rewards[1].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
        Assert.That(rewards[2].ToCurrency(), Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }

    [Test]
    public void 목록이_null이면_FormatException을_던진다()
    {
        // 준비: rewards가 없는 표를 만든다.
        AttendanceRewardTableDTO table = new AttendanceRewardTableDTO { rewards = null };

        // 실행과 확인: 바꾸면 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => table.ToRewards());
    }

    [TestCase("Diamond")]
    [TestCase("1")]
    [TestCase("")]
    [TestCase(null)]
    public void 재화_종류_이름이_아니면_FormatException을_던진다(string type)
    {
        // 준비: 재화 종류 이름이 아닌 type을 가진 1일차 보상 표를 만든다.
        AttendanceRewardTableDTO table = new AttendanceRewardTableDTO
        {
            rewards = new List<AttendanceRewardDTO>
            {
                new AttendanceRewardDTO { day = 1, type = type, amount = 100 },
            },
        };

        // 실행과 확인: 바꾸면 형식 예외가 나야 한다.
        Assert.Throws<FormatException>(() => table.ToRewards());
    }
}
