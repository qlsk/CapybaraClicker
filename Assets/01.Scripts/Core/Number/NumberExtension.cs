using System;
using System.Globalization;

// double 값을 1.50K, 2.30M처럼 줄여 적는 확장 메서드 모음.
public static class NumberExtension
{
    private static readonly string[] Units = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

    public static string ToFormattedString(this double value)
    {
        // 반올림해도 1,000 미만이면 소수 없이 그대로 적는다
        if (Math.Round(value, MidpointRounding.AwayFromZero) < 1000d)
            return value.ToString("F0", CultureInfo.InvariantCulture);

        // 값이 1,000 미만이 될 때까지 나눠 단위 번호를 구한다
        int unit = 0;
        double scaled = value;
        while (scaled >= 1000d && unit < Units.Length - 1)
        {
            scaled /= 1000d;
            unit++;
        }

        // 자릿수 규칙대로 반올림한다
        double rounded = Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);

        // 반올림해서 1000이 되면 다음 단위로 올린다
        if (rounded >= 1000d && unit < Units.Length - 1)
        {
            unit++;
            scaled = value / Math.Pow(1000d, unit);
            rounded = Math.Round(scaled, GetDecimals(scaled), MidpointRounding.AwayFromZero);
        }

        // 반올림 결과 기준으로 소수 자릿수를 다시 정해 마침표 소수점으로 적는다
        return rounded.ToString("F" + GetDecimals(rounded), CultureInfo.InvariantCulture) + Units[unit];
    }

    // 100 이상은 0자리, 10 이상은 1자리, 그 아래는 2자리
    private static int GetDecimals(double scaled)
    {
        if (scaled >= 100d)
            return 0;
        if (scaled >= 10d)
            return 1;
        return 2;
    }
}
