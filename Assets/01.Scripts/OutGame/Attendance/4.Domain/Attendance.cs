using System;

// 받은 칸 수와 마지막 수령 날짜를 들고 오늘 출석 보상을 받을 수 있는지 판단하고 수령하는 엔티티.
public class Attendance : IReadOnlyAttendance
{
    public const int DaysPerCycle = 7;

    public Attendance(int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수가 0~한 바퀴 칸 수 밖이면 만들 수 없다.
        if (claimedCount < 0 || claimedCount > DaysPerCycle)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0~{DaysPerCycle}이어야 합니다.");
        }

        // 받은 칸이 없는데 마지막 수령 날짜가 있으면 맞지 않는 기록이다.
        if (claimedCount == 0 && lastClaimDate != null)
        {
            throw new ArgumentException("받은 칸이 없으면 마지막 수령 날짜도 없어야 합니다.", nameof(lastClaimDate));
        }

        // 받은 칸이 있는데 마지막 수령 날짜가 없으면 맞지 않는 기록이다.
        if (claimedCount > 0 && lastClaimDate == null)
        {
            throw new ArgumentException("받은 칸이 있으면 마지막 수령 날짜도 있어야 합니다.", nameof(lastClaimDate));
        }

        // 받은 칸 수와 마지막 수령 날짜를 저장한다.
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate;
    }

    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public int GetClaimedCountOn(DateTime today)
    {
        // 한 바퀴를 다 받았고 오늘이 마지막 수령 날과 다른 날이면 새 바퀴이므로 0이다.
        if (ClaimedCount == DaysPerCycle && CanClaim(today))
            return 0;

        // 그 밖에는 저장된 받은 칸 수를 그대로 돌려준다.
        return ClaimedCount;
    }

    public bool CanClaim(DateTime today)
    {
        // 마지막 수령 날짜가 없거나 날짜 부분이 오늘과 다르면 받을 수 있다(시각은 무시한다).
        return LastClaimDate == null || LastClaimDate.Value.Date != today.Date;
    }

    public int GetClaimDay(DateTime today)
    {
        // 오늘 받을 수 없으면 예외를 던진다.
        if (!CanClaim(today))
            throw new InvalidOperationException("오늘은 이미 출석 보상을 받았습니다.");

        // 오늘 받을 칸은 받은 칸 수 다음이다.
        return GetClaimedCountOn(today) + 1;
    }

    public bool TryClaim(DateTime today)
    {
        // 오늘 받을 수 없으면 상태를 바꾸지 않고 실패한다.
        if (!CanClaim(today))
            return false;

        // 오늘 기준 받은 칸 수 다음 칸을 받고 마지막 수령 날짜를 오늘로 바꾼다.
        ClaimedCount = GetClaimedCountOn(today) + 1;
        LastClaimDate = today;
        return true;
    }
}
