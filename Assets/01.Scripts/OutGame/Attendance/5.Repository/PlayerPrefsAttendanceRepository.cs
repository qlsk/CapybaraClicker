using System;
using System.Globalization;
using UnityEngine;

// 출석 기록(받은 칸 수와 마지막 수령 날짜)을 PlayerPrefs에 저장하고 불러오는 저장소.
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    // 마지막 수령 날짜를 글자로 저장할 때 쓰는 형식.
    private const string DateFormat = "yyyy-MM-dd";

    // 계정마다 따로 저장하도록 붙인 키. 예: {이메일}_Attendance_ClaimedCount
    private readonly string _claimedCountKey;
    private readonly string _lastClaimDateKey;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일을 붙인 키를 만들어 둔다.
        _claimedCountKey = $"{email}_Attendance_ClaimedCount";
        _lastClaimDateKey = $"{email}_Attendance_LastClaimDate";
    }

    public void Save(Attendance attendance)
    {
        // 받은 칸 수를 저장한다.
        PlayerPrefs.SetInt(_claimedCountKey, attendance.ClaimedCount);

        // 마지막 수령 날짜가 있으면 날짜 글자로 저장하고, 없으면 날짜 키를 지운다.
        if (attendance.LastClaimDate.HasValue)
        {
            PlayerPrefs.SetString(_lastClaimDateKey, attendance.LastClaimDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture));
        }
        else
        {
            PlayerPrefs.DeleteKey(_lastClaimDateKey);
        }

        // 앱이 강제 종료돼도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Attendance Load()
    {
        // 받은 칸 수가 저장된 적 없으면 받은 적 없는 기록으로 시작한다.
        if (!PlayerPrefs.HasKey(_claimedCountKey)) return new Attendance(0, null);

        // 받은 칸 수가 0~7 밖이면 망가진 값이므로 받은 적 없는 기록으로 불러온다.
        int claimedCount = PlayerPrefs.GetInt(_claimedCountKey);
        if (claimedCount < 0 || claimedCount > Attendance.DaysPerCycle) return new Attendance(0, null);

        // 날짜 키가 있으면 읽고, 읽을 수 없으면 망가진 값으로 본다.
        DateTime? lastClaimDate = null;
        if (PlayerPrefs.HasKey(_lastClaimDateKey))
        {
            string dateText = PlayerPrefs.GetString(_lastClaimDateKey);
            if (!DateTime.TryParseExact(dateText, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
            {
                return new Attendance(0, null);
            }

            lastClaimDate = parsed;
        }

        // 0칸·날짜 없음, 1~7칸·날짜 있음이 아니면(출석 규칙 10) 생성자에 넘기기 전에 받은 적 없는 기록으로 바꾼다.
        if ((claimedCount == 0) != (lastClaimDate == null)) return new Attendance(0, null);

        // 올바른 값이면 그대로 기록을 만든다.
        return new Attendance(claimedCount, lastClaimDate);
    }
}
