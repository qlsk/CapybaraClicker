using Lean.Pool;
using UnityEngine;

// 맞은 자리 근처에 랜덤한 오프셋을 주어 대미지 숫자를 띄우는 연출
public class DamageFloaterFeedback : MonoBehaviour, IFeedback
{
    [Header("참조")]
    [SerializeField] private DamageFloater _damageFloaterPrefab;

    [Header("랜덤 오프셋")]
    [SerializeField] private float _offsetX = 0.3f;
    [SerializeField] private float _offsetY = 0.2f;

    private void Awake()
    {
        // 프리팹이 비어 있으면 알린다
        if (_damageFloaterPrefab == null)
            Debug.LogError("DamageFloaterFeedback: DamageFloater 프리팹이 연결되지 않았습니다.", this);
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        if (_damageFloaterPrefab == null)
            return;

        // 1. 맞은 자리에 랜덤 오프셋 더하기
        Vector2 offset = new Vector2(Random.Range(-_offsetX, _offsetX), Random.Range(-_offsetY, _offsetY));
        ClickInfo offsetInfo = new ClickInfo(clickInfo.Damage, clickInfo.HitPosition + offset, clickInfo.ClickType);

        // 2. 풀에서 숫자 프리팹을 꺼내 띄우기
        DamageFloater floater = LeanPool.Spawn(_damageFloaterPrefab);
        floater.Show(offsetInfo);
    }
}
