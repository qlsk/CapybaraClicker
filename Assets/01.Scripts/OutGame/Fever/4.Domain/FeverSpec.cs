using System;
using UnityEngine;

// 피버의 기획 값(필요 누름 수, 지속 시간, 배율)을 담는다. Inspector에서 넣고 코드에서는 읽기만 한다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks = 50;
    [SerializeField] private float _duration = 7f;
    [SerializeField] private double _multiplier = 2;

    public FeverSpec()
    {
        // Unity 직렬화가 부르는 생성자라 비워 둔다. 값은 필드 초기값을 쓴다.
    }

    public FeverSpec(int requiredClicks, float duration, double multiplier)
    {
        // 받은 값을 그대로 넣는다. 값 검사는 Fever를 만들 때 한다.
        _requiredClicks = requiredClicks;
        _duration = duration;
        _multiplier = multiplier;
    }

    public int RequiredClicks => _requiredClicks;

    public float Duration => _duration;

    public double Multiplier => _multiplier;
}
