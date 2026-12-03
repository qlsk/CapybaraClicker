using UnityEngine;

// 자식의 IFeedback을 모아 두고 한꺼번에 재생하는 연출 관리자.
public class FeedbackContainer : MonoBehaviour
{
    private IFeedback[] _feedbacks;

    private void Awake()
    {
        // 자식에 붙은 모든 연출 컴포넌트를 찾아 둔다
        _feedbacks = GetComponentsInChildren<IFeedback>();
    }

    public void PlayAll(ClickInfo clickInfo)
    {
        // 모아 둔 연출에 클릭 정보를 넘기며 차례로 재생한다
        foreach (IFeedback feedback in _feedbacks)
        {
            feedback.PlayFeedback(clickInfo);
        }
    }
}
