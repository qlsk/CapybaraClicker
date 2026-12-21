using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;

// Supabase의 notices 테이블에서 공지 목록을 읽는 저장소.
public class SupabaseNoticeRepository : INoticeRepository
{
    public async UniTask<List<Notice>> LoadAsync()
    {
        // 테이블의 모든 행을 읽는다.
        List<NoticeDTO> rows = await SupabaseApi.GetAllAsync<NoticeDTO>();

        // 최근 공지(큰 id)가 위로 오도록 정렬해 공지로 바꾼다.
        return rows
            .OrderByDescending(row => row.Id)
            .Select(row => row.ToNotice())
            .ToList();
    }
}
