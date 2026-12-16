using System;
using System.Collections.Generic;
using System.Linq;

// 출석 보상 하나. 필드 이름을 JSON 키와 같게 짓는다
[Serializable]
public class AttendanceRewardDTO
{
    public int day;
    public string type;
    public int amount;
}

// 출석 보상 테이블 전체. 서버가 rewards라는 이름으로 보낸 목록이 담긴다
[Serializable]
public class AttendanceRewardTableDTO
{
    public List<AttendanceRewardDTO> rewards;

    public List<AttendanceReward> ToRewards()
    {
        // 목록이 없으면 보상 표로 바꿀 수 없다.
        if (rewards == null)
        {
            throw new FormatException("출석 보상 목록(rewards)이 없습니다.");
        }

        // 일차 순서로 정렬한 뒤 한 줄씩 출석 보상으로 바꾼다.
        return rewards
            .OrderBy(reward => reward.day)
            .Select(reward => new AttendanceReward(ParseType(reward.type), reward.amount))
            .ToList();
    }

    private static CurrencyType ParseType(string type)
    {
        // 재화 종류 이름("Gold", "Gem")이 아니면 막는다. 숫자 문자열도 이름이 아니므로 막는다.
        if (!Enum.TryParse(type, out CurrencyType currencyType) || !Enum.IsDefined(typeof(CurrencyType), type))
        {
            throw new FormatException($"알 수 없는 재화 종류입니다: {type}");
        }

        // 읽은 재화 종류를 돌려준다.
        return currencyType;
    }
}
