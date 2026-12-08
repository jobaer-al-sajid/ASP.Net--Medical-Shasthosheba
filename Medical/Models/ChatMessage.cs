using System.ComponentModel.DataAnnotations;

namespace Medical.Models;

public class ChatMessage
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(450)]
    public string SenderId { get; set; } = "";

    [Required]
    [MaxLength(450)]
    public string ReceiverId { get; set; } = "";

    [Required]
    [MaxLength(1000)]
    public string Text { get; set; } = "";

    public DateTime SentAtUtc { get; set; } = DateTime.UtcNow;

    public bool IsRead { get; set; }

    public int? ReplySeconds { get; set; }
}