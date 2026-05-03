using WorkBalance.Domain.Enums;

namespace WorkBalance.Domain.Entities;

public class ChangeRequest
{
    public int Id { get; set; }
    public int TaskId { get; set; }
    public TaskItem? Task { get; set; }
    public int RequestedById { get; set; }
    public User? RequestedBy { get; set; }
    public string Type { get; set; } = string.Empty;
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
    public ChangeRequestStatus Status { get; set; } = ChangeRequestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? ReviewedById { get; set; }
    public User? ReviewedBy { get; set; }
}
