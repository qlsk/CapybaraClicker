using UnityEngine;
using UnityEngine.UI;

// 공지 창. 닫기 버튼을 누르면 꺼진다.
public class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫도록 연결한다.
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    private void OnCloseButtonClicked()
    {
        // 공지 창을 끈다.
        gameObject.SetActive(false);
    }
}
