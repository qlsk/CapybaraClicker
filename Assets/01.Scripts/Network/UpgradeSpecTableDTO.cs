using System;
using System.Collections.Generic;
using System.Linq;

// 업그레이드 기획 값 한 줄. 필드 이름을 서버 JSON 키와 같게 짓는다
[Serializable]
public class UpgradeSpecDTO
{
    public string type;
    public string name;
    public string description_format;
    public string cost_currency_type;
    public double base_cost;
    public double cost_growth_rate;
    public double effect_per_level;
    public int max_level;
}

// 업그레이드 기획 값 표 전체. 서버가 specs라는 이름으로 보낸 목록이 담긴다
[Serializable]
public class UpgradeSpecTableDTO
{
    public List<UpgradeSpecDTO> specs;

    public List<UpgradeSpec> ToSpecs()
    {
        // 목록이 없으면 기획 값 표로 바꿀 수 없다.
        if (specs == null)
        {
            throw new FormatException("업그레이드 기획 값 목록(specs)이 없습니다.");
        }

        // 한 줄씩 업그레이드 기획 값으로 바꾼다. 종류나 재화 이름이 틀리면 여기서 막힌다.
        List<UpgradeSpec> result = specs
            .Select(spec => new UpgradeSpec(
                ParseEnum<UpgradeType>(spec.type, "업그레이드 종류"),
                spec.name,
                spec.description_format,
                ParseEnum<CurrencyType>(spec.cost_currency_type, "재화 종류"),
                spec.base_cost,
                spec.cost_growth_rate,
                spec.effect_per_level,
                spec.max_level))
            .ToList();

        // 종류마다 정확히 한 줄씩 있어야 한다. 아니면 SO 표로 대신하도록 형식 오류로 본다.
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            int count = result.Count(spec => spec.Type == type);
            if (count != 1)
            {
                throw new FormatException($"업그레이드 종류 {type}가 {count}줄 있습니다. 종류마다 한 줄씩 있어야 합니다.");
            }
        }

        return result;
    }

    private static T ParseEnum<T>(string value, string label) where T : struct, Enum
    {
        // 이름("Gold", "ClickFlat" 등)이 아니면 막는다. 숫자 문자열도 이름이 아니므로 막는다.
        if (value == null || !Enum.IsDefined(typeof(T), value) || !Enum.TryParse(value, out T parsed))
        {
            throw new FormatException($"알 수 없는 {label}입니다: {value}");
        }

        return parsed;
    }
}
