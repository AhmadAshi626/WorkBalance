using WorkBalance.Domain.Enums;

namespace WorkBalance.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }
    public int CreatedById { get; set; }
    public User? CreatedBy { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskComplexity Complexity { get; set; } = TaskComplexity.Medium;
    public int EstimatedHours { get; set; }
    public double Weight { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime DueDate { get; set; }
    public WorkBalance.Domain.Enums.TaskStatus Status { get; set; } = WorkBalance.Domain.Enums.TaskStatus.New;
    public bool IsAcknowledged { get; set; } = false;
    public DateTime? AcknowledgedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<ChangeRequest> ChangeRequests { get; set; } = new List<ChangeRequest>();
}
