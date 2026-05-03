namespace WorkBalance.Domain.Entities;

public class Announcement
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int SentByAdminId { get; set; }
    public User? SentByAdmin { get; set; }
    public int TargetLeaderId { get; set; }
    public User? TargetLeader { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}