// 공지 하나. 서버에서 읽어 온 뒤에는 바뀌지 않는다.
public class Notice
{
    public long Id { get; }
    public NoticeType Type { get; }
    public string Title { get; }
    public string Description { get; }

    public Notice(long id, NoticeType type, string title, string description)
    {
        // 제목과 내용이 비어 있으면 빈 글자로 둔다.
        Id = id;
        Type = type;
        Title = title ?? string.Empty;
        Description = description ?? string.Empty;
    }
}
