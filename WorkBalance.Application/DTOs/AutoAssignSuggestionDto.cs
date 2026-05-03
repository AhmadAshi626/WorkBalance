namespace WorkBalance.Application.DTOs;

public class AutoAssignSuggestionDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public double CurrentWeekWeight { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}
