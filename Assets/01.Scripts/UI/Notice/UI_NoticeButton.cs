using UnityEngine;
using UnityEngine.UI;

// HUD의 공지 버튼. 누르면 꺼져 있는 공지 창을 연다.
public class UI_NoticeButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _popup;

    private void Start()
    {
        // 버튼을 누르면 공지 창을 열도록 연결한다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        // 공지 창을 켠다.
        _popup.SetActive(true);
    }
}
