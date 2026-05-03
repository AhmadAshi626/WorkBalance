namespace WorkBalance.Application.DTOs;

public class AnnouncementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string SentByAdminName { get; set; } = string.Empty;
    public string TargetLeaderName { get; set; } = string.Empty;
    public int TargetLeaderId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}