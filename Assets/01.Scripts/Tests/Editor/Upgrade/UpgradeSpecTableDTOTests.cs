using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// 서버가 보낸 업그레이드 기획 값 JSON을 DTO로 읽고 기획 값 목록으로 맞게 바꾸는지 확인하는 테스트.
public class UpgradeSpecTableDTOTests
{
    private static UpgradeSpecDTO MakeSpec(string type, string currency = "Gold")
    {
        return new UpgradeSpecDTO
        {
            type = type,
            name = type,
            description_format = "{0}",
            cost_currency_type = currency,
            base_cost = 10,
            cost_growth_rate = 1.15,
            effect_per_level = 1,
            max_level = 100,
        };
    }

    private static List<UpgradeSpecDTO> MakeAllSpecs()
    {
        List<UpgradeSpecDTO> list = new List<UpgradeSpecDTO>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType))) list.Add(MakeSpec(type.ToString()));
        return list;
    }

    [Test]
    public void 서버_JSON을_읽어_바꾸면_값이_그대로인_기획_값이_된다()
    {
        // 준비: 서버가 보내는 모양의 JSON을 DTO로 읽는다.
        string json = "{\"specs\":["
            + "{\"type\":\"ClickFlat\",\"name\":\"귤 간식\",\"description_format\":\"클릭 데미지 {0}\",\"cost_currency_type\":\"Gold\",\"base_cost\":10,\"cost_growth_rate\":1.15,\"effect_per_level\":1,\"max_level\":100},"
            + "{\"type\":\"ClickPercent\",\"name\":\"온천 힐링\",\"description_format\":\"클릭 데미지 {0}%\",\"cost_currency_type\":\"Gold\",\"base_cost\":100,\"cost_growth_rate\":1.2,\"effect_per_level\":5,\"max_level\":50},"
            + "{\"type\":\"AutoFlat\",\"name\":\"오리 친구\",\"description_format\":\"오리 친구 데미지 {0}\",\"cost_currency_type\":\"Gold\",\"base_cost\":50,\"cost_growth_rate\":1.18,\"effect_per_level\":1,\"max_level\":100},"
            + "{\"type\":\"AutoPercent\",\"name\":\"카피바라 모자\",\"description_format\":\"오리 친구 데미지 {0}%\",\"cost_currency_type\":\"Gold\",\"base_cost\":200,\"cost_growth_rate\":1.22,\"effect_per_level\":5,\"max_level\":50},"
            + "{\"type\":\"AllPercent\",\"name\":\"황금 카피바라\",\"description_format\":\"모든 데미지 {0}%\",\"cost_currency_type\":\"Gem\",\"base_cost\":10,\"cost_growth_rate\":1.5,\"effect_per_level\":10,\"max_level\":10}]}";
        UpgradeSpecTableDTO table = JsonUtility.FromJson<UpgradeSpecTableDTO>(json);

        // 실행: 기획 값 목록으로 바꾼다.
        List<UpgradeSpec> specs = table.ToSpecs();

        // 확인: 5줄이고 마지막 줄의 값이 JSON과 같아야 한다.
        Assert.That(specs.Count, Is.EqualTo(5));
        UpgradeSpec golden = specs[4];
        Assert.That(golden.Type, Is.EqualTo(UpgradeType.AllPercent));
        Assert.That(golden.Name, Is.EqualTo("황금 카피바라"));
        Assert.That(golden.DescriptionFormat, Is.EqualTo("모든 데미지 {0}%"));
        Assert.That(golden.CostCurrencyType, Is.EqualTo(CurrencyType.Gem));
        Assert.That(golden.BaseCost, Is.EqualTo(10));
        Assert.That(golden.CostGrowthRate, Is.EqualTo(1.5));
        Assert.That(golden.EffectPerLevel, Is.EqualTo(10));
        Assert.That(golden.MaxLevel, Is.EqualTo(10));
    }

    [Test]
    public void 목록이_null이면_FormatException을_던진다()
    {
        UpgradeSpecTableDTO table = new UpgradeSpecTableDTO { specs = null };

        Assert.Throws<FormatException>(() => table.ToSpecs());
    }

    [TestCase("Unknown")]
    [TestCase("0")]
    [TestCase(null)]
    public void 업그레이드_종류_이름이_아니면_FormatException을_던진다(string type)
    {
        // 준비: 첫 줄의 종류를 이름이 아닌 값으로 바꾼다.
        List<UpgradeSpecDTO> list = MakeAllSpecs();
        list[0].type = type;
        UpgradeSpecTableDTO table = new UpgradeSpecTableDTO { specs = list };

        Assert.Throws<FormatException>(() => table.ToSpecs());
    }

    [TestCase("Diamond")]
    [TestCase("1")]
    [TestCase(null)]
    public void 재화_종류_이름이_아니면_FormatException을_던진다(string currency)
    {
        List<UpgradeSpecDTO> list = MakeAllSpecs();
        list[0].cost_currency_type = currency;
        UpgradeSpecTableDTO table = new UpgradeSpecTableDTO { specs = list };

        Assert.Throws<FormatException>(() => table.ToSpecs());
    }

    [Test]
    public void 빠진_종류가_있으면_FormatException을_던진다()
    {
        List<UpgradeSpecDTO> list = MakeAllSpecs();
        list.RemoveAt(0);
        UpgradeSpecTableDTO table = new UpgradeSpecTableDTO { specs = list };

        Assert.Throws<FormatException>(() => table.ToSpecs());
    }

    [Test]
    public void 겹친_종류가_있으면_FormatException을_던진다()
    {
        List<UpgradeSpecDTO> list = MakeAllSpecs();
        list.Add(MakeSpec("ClickFlat"));
        UpgradeSpecTableDTO table = new UpgradeSpecTableDTO { specs = list };

        Assert.Throws<FormatException>(() => table.ToSpecs());
    }
}
