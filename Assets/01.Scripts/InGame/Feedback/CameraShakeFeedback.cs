using DG.Tweening;
using UnityEngine;

// 손으로 누를 때만 메인 카메라를 흔드는 피드백.
public class CameraShakeFeedback : MonoBehaviour, IFeedback
{
    [Header("흔들기 (DOShakePosition)")]
    [SerializeField] private float _duration = 0.15f;
    [SerializeField] private float _strength = 0.12f;
    [SerializeField] private int _vibrato = 10;

    private Transform _cameraTransform;
    private Vector3 _originalPosition;

    private void Awake()
    {
        // 메인 카메라를 한 번 찾아 두고 원래 위치를 저장한다
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("CameraShakeFeedback: Main Camera를 찾을 수 없습니다.", this);
            return;
        }

        _cameraTransform = mainCamera.transform;
        _originalPosition = _cameraTransform.position;
    }

    public void PlayFeedback(ClickInfo clickInfo)
    {
        // 손으로 누른 경우가 아니면 흔들지 않는다
        if (clickInfo.ClickType != ClickType.Manual)
        {
            return;
        }

        // 카메라를 못 찾았으면 조용히 넘기지 않고 오류를 남긴다
        if (_cameraTransform == null)
        {
            Debug.LogError("CameraShakeFeedback: 카메라 참조가 없어 흔들 수 없습니다.", this);
            return;
        }

        // 진행 중인 흔들림을 끊고 원래 위치에서 다시 시작한다
        _cameraTransform.DOKill();
        _cameraTransform.position = _originalPosition;
        _cameraTransform.DOShakePosition(_duration, _strength, _vibrato);
    }
}
