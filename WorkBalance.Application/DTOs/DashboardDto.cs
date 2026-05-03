namespace WorkBalance.Application.DTOs;

public class DashboardDto
{
    public List<MemberWorkloadDto> Members { get; set; } = new();
    public int TotalTasks { get; set; }
    public double TotalWeight { get; set; }
    public int OverloadedCount { get; set; }
    public int AvailableCount { get; set; }
}
