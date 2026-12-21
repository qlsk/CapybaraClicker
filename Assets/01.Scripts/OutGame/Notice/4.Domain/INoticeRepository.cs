using System.Collections.Generic;
using Cysharp.Threading.Tasks;

// 공지 목록을 불러오는 저장소. 공지는 읽기만 하므로 저장하지 않는다.
public interface INoticeRepository
{
    UniTask<List<Notice>> LoadAsync();
}
