using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TeduBlog.Core.Enum;

namespace TeduBlog.Core.Domain.Content;

[Table("PostActivityLogs")]
public class PostActivityLog
{
    [Key]
    public Guid Id { get; set; }
    public Guid PostId { get; set; }

    public PostStatusEnum FromStatus { set; get; }

    public PostStatusEnum ToStatus { set; get; }

    public DateTime DateCreated { get; set; }

    [MaxLength(500)]
    public string? Note { set; get; }

    public Guid UserId { get; set; }

    [MaxLength(250)]
    public string UserName { get; set; }
}
