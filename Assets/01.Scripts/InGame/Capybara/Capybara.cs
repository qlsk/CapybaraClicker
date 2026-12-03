using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 Console에 로그를 남긴다.
public class Capybara : MonoBehaviour
{
    private ScaleFeedback _scaleFeedback;
    private FlashFeedback _flashFeedback;

    private void Awake()
    {
        // 연출 컴포넌트는 자식 Visual에 붙어 있으므로 자식에서 찾는다
        _scaleFeedback = GetComponentInChildren<ScaleFeedback>();
        _flashFeedback = GetComponentInChildren<FlashFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);
        _scaleFeedback.PlayScale();
        _flashFeedback.PlayFlash();
    }
}
