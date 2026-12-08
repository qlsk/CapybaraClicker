using System;

// 출석 기록을 읽기만 하는 인터페이스. 바깥은 이 인터페이스로만 출석 기록을 본다.
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    int GetClaimedCountOn(DateTime today);
    bool CanClaim(DateTime today);
    int GetClaimDay(DateTime today);
}
