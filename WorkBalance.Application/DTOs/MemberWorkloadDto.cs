namespace WorkBalance.Application.DTOs;

public class MemberWorkloadDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int TotalHours { get; set; }
    public double TotalWeight { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<TaskResponseDto> Tasks { get; set; } = new();
}
