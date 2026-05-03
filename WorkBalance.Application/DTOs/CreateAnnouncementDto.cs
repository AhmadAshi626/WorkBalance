namespace WorkBalance.Application.DTOs;

public class CreateAnnouncementDto
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int TargetLeaderId { get; set; }
}