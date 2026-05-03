namespace WorkBalance.Application.DTOs;

public class CreateChangeRequestDto
{
    public int TaskId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string OldValue { get; set; } = string.Empty;
    public string NewValue { get; set; } = string.Empty;
}
