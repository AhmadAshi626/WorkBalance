namespace WorkBalance.Application.DTOs;

public class AnalyticsDto
{
    public List<WeeklyWorkloadDto> WeeklyTrends { get; set; } = new();
    public List<MemberProductivityDto> MemberProductivity { get; set; } = new();
    public int TotalTasksCompleted { get; set; }
    public double AverageCompletionWeight { get; set; }
}

public class WeeklyWorkloadDto
{
    public string Week { get; set; } = string.Empty;
    public double TotalWeight { get; set; }
    public int TotalTasks { get; set; }
}

public class MemberProductivityDto
{
    public string FullName { get; set; } = string.Empty;
    public int TasksCompleted { get; set; }
    public int TotalTasksAssigned { get; set; }
    public double TotalWeight { get; set; }
    public double CompletionRate { get; set; }
}