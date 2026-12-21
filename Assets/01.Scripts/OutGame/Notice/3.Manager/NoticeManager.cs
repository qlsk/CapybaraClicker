using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 공지 목록을 들고 있는 유일한 창구. 불러오기가 끝나면 OnNoticesChanged로 알린다.
public class NoticeManager : SingletonBehaviour<NoticeManager>
{
    private INoticeRepository _repository;
    private List<Notice> _notices = new List<Notice>();

    public event Action OnNoticesChanged;

    public IReadOnlyList<Notice> Notices => _notices;

    // 마지막 불러오기가 실패했는지.
    public bool HasLoadFailed { get; private set; }

    protected override void OnAwake()
    {
        // 서버의 공지 저장소를 쓴다.
        _repository = new SupabaseNoticeRepository();
    }

    public async UniTask LoadAsync()
    {
        try
        {
            // 서버에서 공지 목록을 읽어 바꿔 든다.
            _notices = await _repository.LoadAsync();
            HasLoadFailed = false;
        }
        catch (Exception exception)
        {
            // 읽지 못하면 실패로 표시한다. 이전 목록은 그대로 둔다.
            HasLoadFailed = true;
            Debug.LogWarning($"[{nameof(NoticeManager)}] 공지 목록을 불러오지 못했습니다. {exception.Message}");
        }

        // 기다리는 사이 이 오브젝트가 사라졌으면 알리지 않는다.
        if (this == null) return;

        // 성공과 실패 모두 알린다.
        OnNoticesChanged?.Invoke();
    }
}
