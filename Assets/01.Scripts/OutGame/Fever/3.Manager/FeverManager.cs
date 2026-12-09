using System;
using UnityEngine;

// 피버 상태를 들고 바꾸는 유일한 창구. 바뀌면 OnFeverChanged로 알린다.
public class FeverManager : SingletonBehaviour<FeverManager>
{
    [SerializeField] private FeverSpecSO _spec;

    private Fever _fever;

    public event Action OnFeverChanged;

    public IReadOnlyFever Fever => _fever;

    // 공격 대미지에 곱할 배율. 피버 중이면 피버 배율, 아니면 1.
    public double DamageMultiplier => _fever.DamageMultiplier;

    protected override void OnAwake()
    {
        // 기획 값이 연결되지 않았으면 만들 수 없다.
        if (_spec == null)
        {
            throw new InvalidOperationException($"{nameof(FeverManager)}에 피버 기획 값(FeverSpecSO)이 연결되지 않았습니다.");
        }

        // 기획 값으로 충전 0인 피버를 만든다. 저장하지 않으므로 씬에 들어올 때마다 처음부터다.
        _fever = new Fever(_spec.Spec);
    }

    private void Update()
    {
        // 시간을 넘기기 전의 피버 여부를 기억해 둔다.
        bool wasActive = _fever.IsActive;

        // 지난 게임 시간만큼 남은 피버 시간을 줄인다.
        _fever.Tick(Time.deltaTime);

        // 피버 중이면 줄어드는 게이지를 그리도록 매 프레임 알리고, 피버가 끝난 프레임에도 알린다.
        if (_fever.IsActive || _fever.IsActive != wasActive) OnFeverChanged?.Invoke();
    }

    public void Charge()
    {
        // 게이지를 한 칸 채운다.
        _fever.Charge();

        // 바뀐 것이 없어도 언제나 알린다. 다시 그려도 같은 화면이다.
        OnFeverChanged?.Invoke();
    }
}
