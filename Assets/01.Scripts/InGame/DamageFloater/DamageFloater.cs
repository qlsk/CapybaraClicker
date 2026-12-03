using DG.Tweening;
using Lean.Pool;
using TMPro;
using UnityEngine;

// 대미지 숫자를 띄워 튀어나오게 하고, 위로 올리며 흐려지게 한 뒤 풀에 반납하는 클래스
public class DamageFloater : MonoBehaviour
{
    private static readonly Color ManualColor = Color.white;
    private static readonly Color AutoColor = new Color(0.53f, 0.81f, 0.98f);

    [Header("참조")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("크기")]
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private float _autoScale = 0.85f;
    [SerializeField] private float _startScaleRatio = 0.3f;

    [Header("시간 (초)")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _fadeStartTime = 0.4f;

    [Header("이동")]
    [SerializeField] private float _riseDistance = 1f;

    private Sequence _sequence;

    public void Show(ClickInfo clickInfo)
    {
        // 1. 이전 Tween 정리
        _sequence?.Kill();

        // 2. 위치 설정
        transform.position = clickInfo.HitPosition;

        // 3. 종류에 따라 색과 목표 크기 정하기
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? ManualColor : AutoColor;
        float targetScale = isManual ? _manualScale : _autoScale;

        // 4. 글자와 시작 상태 설정
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;
        transform.localScale = Vector3.one * (targetScale * _startScaleRatio);

        // 5. 튀어나오기, 위로 오르기, 흐려지기를 한 Sequence로 묶고, 오브젝트가 먼저 사라지면 끊고, 끝나면 풀에 반납하기
        float fadeDuration = Mathf.Max(0f, _riseDuration - _fadeStartTime);
        _sequence = DOTween.Sequence()
            .Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack))
            .Insert(0f, transform.DOMoveY(clickInfo.HitPosition.y + _riseDistance, _riseDuration))
            .Insert(_fadeStartTime, _damageText.DOFade(0f, fadeDuration))
            .SetLink(gameObject)
            .OnComplete(() => LeanPool.Despawn(gameObject));
    }

    private void OnDestroy()
    {
        // 남은 Tween 끊기
        _sequence?.Kill();
    }
}
