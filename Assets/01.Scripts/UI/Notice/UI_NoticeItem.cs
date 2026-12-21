using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 목록의 한 줄. 공지 종류에 맞는 태그와 제목, 내용을 그리고, 누르면 OnClicked로 알린다.
public class UI_NoticeItem : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_NoticeTag _tag;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;

    private Notice _notice;

    public event Action<Notice> OnClicked;

    private void Awake()
    {
        // 줄을 누르면 이 공지를 알리도록 연결한다.
        _button.onClick.AddListener(() => OnClicked?.Invoke(_notice));
    }

    public void Set(Notice notice)
    {
        // 누를 때 알릴 공지를 기억한다.
        _notice = notice;

        // 종류 태그와 제목, 내용을 그린다.
        _tag.Set(notice.Type);
        _titleText.text = notice.Title;
        _descriptionText.text = notice.Description;
    }
}
