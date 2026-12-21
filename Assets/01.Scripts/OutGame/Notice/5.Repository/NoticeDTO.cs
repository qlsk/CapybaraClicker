using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// notices 테이블의 한 행. ORM으로 열 이름과 프로퍼티를 짝짓는다.
[Table("notices")]
public class NoticeDTO : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("description")] public string Description { get; set; }

    public Notice ToNotice()
    {
        // 종류 이름("Notice", "Event", "Update")이 아니거나 비어 있으면 일반 공지로 본다.
        NoticeType type = NoticeType.Notice;
        if (Type != null && Enum.IsDefined(typeof(NoticeType), Type)) type = Enum.Parse<NoticeType>(Type);

        // 읽은 값으로 공지를 만든다.
        return new Notice(Id, type, Title, Description);
    }
}
