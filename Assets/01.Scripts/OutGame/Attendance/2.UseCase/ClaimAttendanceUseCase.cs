// 시나리오: 오늘 출석 보상을 받아 재화를 더하고 출석 기록을 남긴다.
public class ClaimAttendanceUseCase
{
    public bool CanExecute()
    {
        // 보상 표가 잘못됐으면 받을 수 없다.
        AttendanceManager manager = AttendanceManager.Instance;
        if (!manager.IsRewardTableValid) return false;

        // 오늘 받을 수 있는지 출석 기록에 묻는다.
        return manager.Attendance.CanClaim(manager.Today);
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 바꾸지 않고 실패한다.
        if (!CanExecute())
        {
            return false;
        }

        // 오늘 칸의 보상을 먼저 재화에 더한다. 이 순서라야 출석 변경 알림을 받은 화면이 늘어난 골드를 본다.
        AttendanceManager manager = AttendanceManager.Instance;
        int day = manager.Attendance.GetClaimDay(manager.Today);
        CurrencyManager.Instance.Add(manager.GetReward(day).ToCurrency());

        // 그 뒤에 출석 기록을 남긴다.
        return manager.TryClaim();
    }
}
