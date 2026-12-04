using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 Console에 로그를 남긴다.
public class Capybara : MonoBehaviour
{
    private FeedbackContainer _feedbackContainer;

    private void Awake()
    {
        _feedbackContainer = GetComponent<FeedbackContainer>();
    }

    public void Hit(ClickInfo clickInfo)
    {
        Debug.Log($"카피바라를 때렸다! 대미지: {clickInfo.Damage}");

        CurrencyManager.Instance.Add(new Currency(CurrencyType.Gold, clickInfo.Damage));
        _feedbackContainer.PlayAll(clickInfo);
    }
}
