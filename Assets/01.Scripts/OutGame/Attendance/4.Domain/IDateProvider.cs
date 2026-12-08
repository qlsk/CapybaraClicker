using System;

// 오늘 날짜를 알려 주는 인터페이스. 구현은 5계층이 맡는다.
public interface IDateProvider
{
    DateTime Today { get; }
}
