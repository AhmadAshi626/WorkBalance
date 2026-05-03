namespace WorkBalance.Application.DTOs;

public class CreateTeamDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? LeaderId { get; set; }
}