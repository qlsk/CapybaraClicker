using System;

// 기기 시계로 오늘 날짜(시각 없는 날짜)를 알려 주는 구현.
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today => DateTime.Now.Date;
}
