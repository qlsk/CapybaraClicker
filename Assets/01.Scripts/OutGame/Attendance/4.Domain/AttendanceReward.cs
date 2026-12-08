using System;
using UnityEngine;

// 출석 칸 하나의 보상(재화 종류와 금액)을 담는 기획 값. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type = CurrencyType.Gold;
    [SerializeField] private double _amount = 100;

    public AttendanceReward()
    {
        // Unity 직렬화가 부르는 생성자라 비워 둔다. 값은 필드 초기값을 쓴다.
    }

    public AttendanceReward(CurrencyType type, double amount)
    {
        // 구현 전 껍데기: Green 단계에서 채운다.
        throw new NotImplementedException();
    }

    // 구현 전 껍데기: Green 단계에서 채운다.
    public CurrencyType Type => throw new NotImplementedException();

    // 구현 전 껍데기: Green 단계에서 채운다.
    public double Amount => throw new NotImplementedException();

    public Currency ToCurrency()
    {
        // 구현 전 껍데기: Green 단계에서 채운다.
        throw new NotImplementedException();
    }
}
