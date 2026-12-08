using System;
using NUnit.Framework;

// 출석 기록이 오늘 받을 수 있는지 판단하고 수령 때 받은 칸 수와 날짜를 맞게 바꾸는지 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Dec08 = new DateTime(2026, 12, 8);

    // ===== Attendance =====

    [Test]
    public void 받은_적_없는_기록에서_2026_12_08에_물으면_받을_수_있다()
    {
        // 준비: 받은 적 없는 기록(0칸, 날짜 없음)을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 2026-12-08에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec08);

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 받은_적_없는_기록에서_2026_12_08에_오늘_칸을_물으면_1이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 2026-12-08의 오늘 칸을 묻는다.
        int day = attendance.GetClaimDay(Dec08);

        // 확인: 1일차여야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 받은_적_없는_기록으로_2026_12_08에_수령하면_성공하고_1칸_날짜는_2026_12_08이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 2026-12-08에 수령한다.
        bool claimed = attendance.TryClaim(Dec08);

        // 확인: 성공하고 받은 칸은 1, 마지막 수령 날짜는 2026-12-08이어야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec08));
    }

    [Test]
    public void 전날_1일차를_받은_기록으로_다음_날_2026_12_09에_수령하면_성공하고_2칸이다()
    {
        // 준비: 2026-12-08에 1일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(1, Dec08);

        // 실행: 다음 날 2026-12-09에 수령한다.
        bool claimed = attendance.TryClaim(new DateTime(2026, 12, 9));

        // 확인: 성공하고 받은 칸은 2여야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
    }

    [Test]
    public void 사흘_뒤_2026_12_11에_물으면_받을_수_있다()
    {
        // 준비: 2026-12-08에 2일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(2, Dec08);

        // 실행: 사흘 뒤 2026-12-11에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 11));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 사흘_뒤_2026_12_11에_오늘_칸을_물으면_3이다()
    {
        // 준비: 2026-12-08에 2일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(2, Dec08);

        // 실행: 사흘 뒤 2026-12-11의 오늘 칸을 묻는다.
        int day = attendance.GetClaimDay(new DateTime(2026, 12, 11));

        // 확인: 3일차여야 한다(누적).
        Assert.That(day, Is.EqualTo(3));
    }

    [Test]
    public void 칸_0_날짜_없음으로_만들면_ClaimedCount는_0_LastClaimDate는_null이다()
    {
        // 준비와 실행: 0칸, 날짜 없음으로 만든다.
        Attendance attendance = new Attendance(0, null);

        // 확인: 칸은 0, 날짜는 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_2_2026_12_08로_만들면_ClaimedCount는_2_LastClaimDate는_2026_12_08이다()
    {
        // 준비와 실행: 2칸, 2026-12-08로 만든다.
        Attendance attendance = new Attendance(2, Dec08);

        // 확인: 칸은 2, 날짜는 2026-12-08이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec08));
    }

    [Test]
    public void 같은_날_2026_12_08에_물으면_받을_수_없다()
    {
        // 준비: 2026-12-08에 1일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(1, Dec08);

        // 실행: 같은 날 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec08);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 과거_날짜_2026_12_05에_물으면_받을_수_있다()
    {
        // 준비: 2026-12-08에 2일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(2, Dec08);

        // 실행: 과거 날짜 2026-12-05에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 5));

        // 확인: 받을 수 있어야 한다(시계 조작을 막지 않음).
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 과거_날짜_2026_12_05에_오늘_칸을_물으면_3이다()
    {
        // 준비: 2026-12-08에 2일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(2, Dec08);

        // 실행: 과거 날짜 2026-12-05의 오늘 칸을 묻는다.
        int day = attendance.GetClaimDay(new DateTime(2026, 12, 5));

        // 확인: 3일차여야 한다.
        Assert.That(day, Is.EqualTo(3));
    }

    [Test]
    public void 다음_날_2026_12_09에_받은_칸_수를_물으면_저장된_값_그대로_3이다()
    {
        // 준비: 2026-12-08에 3일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(3, Dec08);

        // 실행: 다음 날 2026-12-09의 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountOn(new DateTime(2026, 12, 9));

        // 확인: 저장된 값 3 그대로여야 한다(바퀴 리셋은 이슈 3).
        Assert.That(count, Is.EqualTo(3));
    }

    [Test]
    public void 같은_객체로_2026_12_08에_두_번_수령하면_첫_번째는_true_두_번째는_false이고_1칸이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 같은 날 두 번 수령한다.
        bool first = attendance.TryClaim(Dec08);
        bool second = attendance.TryClaim(Dec08);

        // 확인: 첫 번째만 성공하고 받은 칸은 1이어야 한다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 같은_날_2026_12_08에_수령하면_실패하고_기록은_그대로다()
    {
        // 준비: 2026-12-08에 1일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(1, Dec08);

        // 실행: 같은 날 수령한다.
        bool claimed = attendance.TryClaim(Dec08);

        // 확인: 실패하고 칸 1, 날짜 2026-12-08이 그대로여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec08));
    }

    [Test]
    public void 같은_날_2026_12_08에_오늘_칸을_물으면_InvalidOperationException을_던진다()
    {
        // 준비: 2026-12-08에 1일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(1, Dec08);

        // 실행과 확인: 같은 날 오늘 칸을 물으면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => attendance.GetClaimDay(Dec08));
    }

    [Test]
    public void 같은_날_시각이_붙은_2026_12_08_23시_59분에_물으면_받을_수_없다()
    {
        // 준비: 2026-12-08에 1일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(1, Dec08);

        // 실행: 같은 날이지만 시각이 붙은 2026-12-08 23:59에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 8, 23, 59, 0));

        // 확인: 같은 날 판단이 시각에 흔들리지 않아 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 같은_객체로_2026_12_08_2026_12_09_순서로_수령하면_둘_다_성공하고_2칸_날짜는_2026_12_09이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);
        DateTime dec09 = new DateTime(2026, 12, 9);

        // 실행: 이틀 연속으로 수령한다.
        bool first = attendance.TryClaim(Dec08);
        bool second = attendance.TryClaim(dec09);

        // 확인: 둘 다 성공하고 받은 칸은 2, 마지막 수령 날짜는 2026-12-09여야 한다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(2));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(dec09));
    }

    [Test]
    public void 받은_적_없는_기록에서_2026_12_08에_받은_칸_수를_물으면_0이다()
    {
        // 준비: 받은 적 없는 기록을 만든다.
        Attendance attendance = new Attendance(0, null);

        // 실행: 2026-12-08의 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountOn(Dec08);

        // 확인: 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 같은_날_시각이_붙은_2026_12_08_23시_59분에_수령하면_실패하고_기록은_그대로다()
    {
        // 준비: 2026-12-08에 1일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(1, Dec08);

        // 실행: 같은 날이지만 시각이 붙은 2026-12-08 23:59에 수령한다.
        bool claimed = attendance.TryClaim(new DateTime(2026, 12, 8, 23, 59, 0));

        // 확인: 실패하고 칸 1, 날짜 2026-12-08이 그대로여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec08));
    }

    [Test]
    public void 과거_날짜_2026_12_05에_수령하면_성공하고_3칸_날짜는_2026_12_05이다()
    {
        // 준비: 2026-12-08에 2일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(2, Dec08);
        DateTime dec05 = new DateTime(2026, 12, 5);

        // 실행: 과거 날짜 2026-12-05에 수령한다.
        bool claimed = attendance.TryClaim(dec05);

        // 확인: 성공하고 받은 칸은 3, 마지막 수령 날짜는 2026-12-05여야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(dec05));
    }

    // ===== Attendance (이슈 3: 7칸 한 바퀴와 다시 시작) =====

    [Test]
    public void 칸_7_2026_12_08_기록에서_다음_날_2026_12_09에_받은_칸_수를_물으면_0이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 다음 날 2026-12-09의 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountOn(new DateTime(2026, 12, 9));

        // 확인: 한 바퀴를 마쳐 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_다음_날_2026_12_09에_오늘_칸을_물으면_1이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 다음 날 2026-12-09의 오늘 칸을 묻는다.
        int day = attendance.GetClaimDay(new DateTime(2026, 12, 9));

        // 확인: 다시 1일차여야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 칸_7_2026_12_08_기록으로_다음_날_2026_12_09에_수령하면_true이고_1칸_날짜는_2026_12_09이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);
        DateTime dec09 = new DateTime(2026, 12, 9);

        // 실행: 다음 날 2026-12-09에 수령한다.
        bool claimed = attendance.TryClaim(dec09);

        // 확인: 성공하고 받은 칸은 1, 마지막 수령 날짜는 2026-12-09여야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(dec09));
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_다음_날_2026_12_09에_물으면_받을_수_있다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 다음 날 2026-12-09에 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(new DateTime(2026, 12, 9));

        // 확인: 받을 수 있어야 한다.
        Assert.That(canClaim, Is.True);
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_2026_12_09에_받은_칸_수와_오늘_칸을_물은_뒤에도_ClaimedCount는_7이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);
        DateTime dec09 = new DateTime(2026, 12, 9);

        // 실행: 2026-12-09의 받은 칸 수와 오늘 칸을 묻는다.
        attendance.GetClaimedCountOn(dec09);
        attendance.GetClaimDay(dec09);

        // 확인: 저장된 받은 칸 수는 7 그대로여야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_같은_날_2026_12_08에_받은_칸_수를_물으면_7이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 같은 날 2026-12-08의 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountOn(Dec08);

        // 확인: 7이어야 한다.
        Assert.That(count, Is.EqualTo(7));
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_같은_날_2026_12_08에_물으면_받을_수_없다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 같은 날 받을 수 있는지 묻는다.
        bool canClaim = attendance.CanClaim(Dec08);

        // 확인: 받을 수 없어야 한다.
        Assert.That(canClaim, Is.False);
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_과거_날짜_2026_12_01에_받은_칸_수를_물으면_0이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 과거 날짜 2026-12-01의 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountOn(new DateTime(2026, 12, 1));

        // 확인: 0이어야 한다.
        Assert.That(count, Is.EqualTo(0));
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_과거_날짜_2026_12_01에_오늘_칸을_물으면_1이다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 과거 날짜 2026-12-01의 오늘 칸을 묻는다.
        int day = attendance.GetClaimDay(new DateTime(2026, 12, 1));

        // 확인: 1일차여야 한다.
        Assert.That(day, Is.EqualTo(1));
    }

    [Test]
    public void 칸_6_2026_12_08_기록에서_다음_날_2026_12_09에_받은_칸_수를_물으면_6이다()
    {
        // 준비: 2026-12-08에 6일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(6, Dec08);

        // 실행: 다음 날 2026-12-09의 받은 칸 수를 묻는다.
        int count = attendance.GetClaimedCountOn(new DateTime(2026, 12, 9));

        // 확인: 리셋은 7칸일 때만이므로 6이어야 한다.
        Assert.That(count, Is.EqualTo(6));
    }

    [Test]
    public void 칸_6_2026_12_08_기록으로_다음_날_2026_12_09에_수령하면_true이고_7칸_날짜는_2026_12_09이다()
    {
        // 준비: 2026-12-08에 6일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(6, Dec08);
        DateTime dec09 = new DateTime(2026, 12, 9);

        // 실행: 다음 날 2026-12-09에 수령한다.
        bool claimed = attendance.TryClaim(dec09);

        // 확인: 성공하고 받은 칸은 7, 마지막 수령 날짜는 2026-12-09여야 한다.
        Assert.That(claimed, Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(dec09));
    }

    [Test]
    public void 칸_0에서_7까지의_기록_8개에서_받을_수_있는_날에_오늘_칸을_물으면_언제나_1에서_7_안에_있다()
    {
        // 준비: 0칸·날짜 없음과 1~7칸·2026-12-08인 기록 8개, 받을 수 있는 날 둘을 정한다.
        int[] claimedCounts = { 0, 1, 2, 3, 4, 5, 6, 7 };
        DateTime[] days = { new DateTime(2026, 12, 9), new DateTime(2026, 12, 1) };

        foreach (int claimedCount in claimedCounts)
        {
            foreach (DateTime today in days)
            {
                // 준비: 기록마다 새 객체를 만든다(0칸이면 날짜 없음).
                DateTime? lastClaimDate = claimedCount == 0 ? null : Dec08;
                Attendance attendance = new Attendance(claimedCount, lastClaimDate);

                // 실행: 받을 수 있는 날의 오늘 칸을 묻는다.
                int day = attendance.GetClaimDay(today);

                // 확인: 1~7 안에 있어야 한다.
                Assert.That(day, Is.InRange(1, Attendance.DaysPerCycle), $"기록 {claimedCount}칸, 날짜 {today:yyyy-MM-dd}");
            }
        }
    }

    [Test]
    public void 칸_7_2026_12_08_기록에서_같은_날_2026_12_08에_오늘_칸을_물으면_InvalidOperationException을_던진다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행과 확인: 같은 날 오늘 칸을 물으면 예외가 나야 한다.
        Assert.Throws<InvalidOperationException>(() => attendance.GetClaimDay(Dec08));
    }

    [Test]
    public void 칸_7_2026_12_08_기록으로_같은_날_2026_12_08에_수령하면_false이고_기록은_그대로다()
    {
        // 준비: 2026-12-08에 7일차를 받은 기록을 만든다.
        Attendance attendance = new Attendance(7, Dec08);

        // 실행: 같은 날 수령한다.
        bool claimed = attendance.TryClaim(Dec08);

        // 확인: 실패하고 칸 7, 날짜 2026-12-08이 그대로여야 한다.
        Assert.That(claimed, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(7));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec08));
    }

    // ===== Attendance 생성자 (이슈 4: 기록 검사) =====

    [Test]
    public void 칸_0_날짜_없음이면_예외_없이_만들어지고_ClaimedCount는_0_LastClaimDate는_null이다()
    {
        // 준비: 만든 기록을 담을 변수를 둔다.
        Attendance attendance = null;

        // 실행: 0칸, 날짜 없음으로 만든다. 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => attendance = new Attendance(0, null));

        // 확인: 칸은 0, 날짜는 null이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
        Assert.That(attendance.LastClaimDate, Is.Null);
    }

    [Test]
    public void 칸_3_2026_12_08이면_예외_없이_만들어지고_ClaimedCount는_3_LastClaimDate는_2026_12_08이다()
    {
        // 준비: 만든 기록을 담을 변수를 둔다.
        Attendance attendance = null;

        // 실행: 3칸, 2026-12-08로 만든다. 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => attendance = new Attendance(3, Dec08));

        // 확인: 칸은 3, 날짜는 2026-12-08이어야 한다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Dec08));
    }

    [Test]
    public void 칸_1_2026_12_08이면_예외_없이_만들어진다()
    {
        // 실행과 확인: 1칸, 2026-12-08로 만들면 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Attendance(1, Dec08));
    }

    [Test]
    public void 칸_7_2026_12_08이면_예외_없이_만들어진다()
    {
        // 실행과 확인: 7칸, 2026-12-08로 만들면 예외가 나지 않아야 한다.
        Assert.DoesNotThrow(() => new Attendance(7, Dec08));
    }

    [Test]
    public void 칸_음수_1_날짜_없음이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: -1칸, 날짜 없음으로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(-1, null));
    }

    [Test]
    public void 칸_8_2026_12_08이면_ArgumentOutOfRangeException을_던진다()
    {
        // 실행과 확인: 8칸, 2026-12-08로 만들면 범위 예외가 나야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(8, Dec08));
    }

    [Test]
    public void 칸_0_2026_12_08이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 0칸인데 날짜가 있으면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(0, Dec08));
    }

    [Test]
    public void 칸_1_날짜_없음이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 1칸인데 날짜가 없으면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(1, null));
    }

    [Test]
    public void 칸_7_날짜_없음이면_ArgumentException을_던진다()
    {
        // 실행과 확인: 7칸인데 날짜가 없으면 예외가 나야 한다.
        Assert.Throws<ArgumentException>(() => new Attendance(7, null));
    }
}
