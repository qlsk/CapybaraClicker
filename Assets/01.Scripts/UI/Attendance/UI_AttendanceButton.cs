using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼. 누르면 꺼져 있는 출석 창을 연다.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _popup;

    private void Start()
    {
        // 버튼을 누르면 출석 창을 열도록 연결한다.
        _button.onClick.AddListener(OnButtonClicked);
    }

    private void OnButtonClicked()
    {
        // 출석 창을 켠다. 칸 채우기는 출석 창이 켜질 때 한다.
        _popup.SetActive(true);
    }
}
