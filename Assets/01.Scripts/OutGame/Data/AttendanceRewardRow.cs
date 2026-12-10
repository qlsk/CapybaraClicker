using CsvHelper.Configuration.Attributes;

// 출석 보상 CSV 한 줄(day,type,amount)을 그대로 받는 클래스.
public class AttendanceRewardRow
{
    [Name("day")] public int Day { get; set; }

    [Name("type")] public CurrencyType Type { get; set; }

    [Name("amount")] public double Amount { get; set; }
}
