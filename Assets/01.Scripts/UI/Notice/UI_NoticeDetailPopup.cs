using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 상세 창. 고른 공지의 태그와 제목, 내용을 보여 주고, 목록 버튼은 상세 창만, 닫기 버튼은 공지 창까지 닫는다.
public class UI_NoticeDetailPopup : MonoBehaviour
{
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _subjectText;
    [SerializeField] private TextMeshProUGUI _bodyText;
    [SerializeField] private Button _listButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private GameObject _listPopup;

    private void Awake()
    {
        // 목록 버튼과 닫기 버튼을 연결한다.
        _listButton.onClick.AddListener(OnListButtonClicked);
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    public void Open(Notice notice)
    {
        // 종류 태그와 제목, 내용을 그리고 창을 켠다.
        _tag.Set(notice.Type);
        _subjectText.text = notice.Title;
        _bodyText.text = notice.Description;
        gameObject.SetActive(true);
    }

    private void OnListButtonClicked()
    {
        // 상세 창만 꺼서 공지 목록으로 돌아간다.
        gameObject.SetActive(false);
    }

    private void OnCloseButtonClicked()
    {
        // 상세 창과 공지 창을 함께 끈다.
        gameObject.SetActive(false);
        _listPopup.SetActive(false);
    }
}
