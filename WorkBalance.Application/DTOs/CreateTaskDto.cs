namespace WorkBalance.Application.DTOs;

public class CreateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int AssignedUserId { get; set; }
    public string Priority { get; set; } = "Medium";
    public string Complexity { get; set; } = "Medium";
    public int EstimatedHours { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
}
