using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 공지 종류 태그. 종류에 맞는 태그 그림과 글자를 그린다.
public class UI_NoticeTag : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private TextMeshProUGUI _label;

    [SerializeField] private Sprite _noticeSprite;
    [SerializeField] private Sprite _eventSprite;
    [SerializeField] private Sprite _updateSprite;

    public void Set(NoticeType type)
    {
        // 종류에 맞는 태그 그림과 글자를 고른다.
        switch (type)
        {
            case NoticeType.Event:
                _image.sprite = _eventSprite;
                _label.text = "이벤트";
                break;
            case NoticeType.Update:
                _image.sprite = _updateSprite;
                _label.text = "업데이트";
                break;
            default:
                _image.sprite = _noticeSprite;
                _label.text = "공지";
                break;
        }
    }
}
