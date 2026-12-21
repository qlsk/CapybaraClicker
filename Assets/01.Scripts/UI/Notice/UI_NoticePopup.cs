using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

// 공지 창. 켜질 때 공지 목록을 불러와 한 줄씩 띄우고, 닫기 버튼을 누르면 꺼진다.
public class UI_NoticePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Transform _content;
    [SerializeField] private UI_NoticeItem _itemPrefab;
    [SerializeField] private GameObject _errorText;
    [SerializeField] private UI_NoticeDetailPopup _detailPopup;

    private void Awake()
    {
        // 닫기 버튼을 누르면 창을 닫도록 연결한다.
        _closeButton.onClick.AddListener(OnCloseButtonClicked);
    }

    private void OnEnable()
    {
        // 불러오기가 끝나면 다시 그리도록 구독하고, 지금 든 목록으로 먼저 그린다.
        NoticeManager.Instance.OnNoticesChanged += Refresh;
        Refresh();

        // 창을 열 때마다 서버에서 새로 불러온다.
        NoticeManager.Instance.LoadAsync().Forget();
    }

    private void OnDisable()
    {
        // 구독을 해제한다. 매니저가 먼저 사라졌으면 건너뛴다.
        NoticeManager manager = NoticeManager.Instance;
        if (manager == null) return;
        manager.OnNoticesChanged -= Refresh;
    }

    private void Refresh()
    {
        // 이전에 만든 줄을 모두 지운다.
        foreach (Transform child in _content) Destroy(child.gameObject);

        // 공지마다 한 줄씩 만들어 채우고, 누르면 상세 창을 열도록 연결한다.
        foreach (Notice notice in NoticeManager.Instance.Notices)
        {
            UI_NoticeItem item = Instantiate(_itemPrefab, _content);
            item.Set(notice);
            item.OnClicked += _detailPopup.Open;
        }

        // 불러오기에 실패했으면 안내 문구를 켠다.
        _errorText.SetActive(NoticeManager.Instance.HasLoadFailed);
    }

    private void OnCloseButtonClicked()
    {
        // 공지 창을 끈다.
        gameObject.SetActive(false);
    }
}
