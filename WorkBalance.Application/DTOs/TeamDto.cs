namespace WorkBalance.Application.DTOs;

public class TeamDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? LeaderId { get; set; }
    public string LeaderName { get; set; } = string.Empty;
    public int MemberCount { get; set; }
    public double TotalWeight { get; set; }
    public string Status { get; set; } = string.Empty;
}