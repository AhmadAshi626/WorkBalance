namespace WorkBalance.Application.DTOs;

public class TaskResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AssignedUserName { get; set; } = string.Empty;
    public int AssignedUserId { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string Complexity { get; set; } = string.Empty;
    public int EstimatedHours { get; set; }
    public double Weight { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsAcknowledged { get; set; }
    public DateTime CreatedAt { get; set; }
}
