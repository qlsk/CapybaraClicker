// 출석 기록을 저장하고 불러오는 저장소.
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
