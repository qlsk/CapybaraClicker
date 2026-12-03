using UnityEngine;

// 클릭으로 맞는 카피바라. 맞으면 Console에 로그를 남긴다.
public class Capybara : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void Hit(double damage)
    {
        Debug.Log($"카피바라를 때렸다! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.PlayFeedback();
        }
    }
}
