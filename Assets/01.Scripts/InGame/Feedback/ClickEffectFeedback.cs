using Lean.Pool;
using UnityEngine;

// 플레이어가 손으로 클릭한 위치에 이펙트를 만들어 재생하는 연출
public class ClickEffectFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private ParticleSystem _effectPrefab;

    [Header("이펙트")]
    [SerializeField] private float _effectLifetime = 1f;

    private void Awake()
    {
        // 프리팹이 비어 있으면 알린다
        if (_effectPrefab == null)
            Debug.LogError("ClickEffectFeedback: 이펙트 프리팹이 연결되지 않았습니다.", this);
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 1. 프리팹이 없거나 오리의 자동 공격이면 건너뛴다
        if (_effectPrefab == null || clickInfo.ClickType != ClickType.Manual)
            return;

        // 2. 풀에서 이펙트를 꺼내 클릭한 위치에서 재생한다
        ParticleSystem effect = LeanPool.Spawn(_effectPrefab, clickInfo.HitPosition, Quaternion.identity);
        effect.Play();

        // 3. 재생이 끝날 즈음 이펙트를 풀에 반납한다
        LeanPool.Despawn(effect, _effectLifetime);
    }
}
