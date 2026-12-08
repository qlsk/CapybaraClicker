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
        // 받은 종류와 금액을 그대로 넣는다. 값 검사는 Currency로 바꿀 때 한다.
        _type = type;
        _amount = amount;
    }

    public CurrencyType Type => _type;

    public double Amount => _amount;

    public Currency ToCurrency()
    {
        // 종류와 금액으로 재화 값을 만든다. 잘못된 값은 Currency 생성자가 막는다.
        return new Currency(_type, _amount);
    }
}
