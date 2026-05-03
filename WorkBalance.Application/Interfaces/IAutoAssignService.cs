using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface IAutoAssignService
{
    Task<AutoAssignSuggestionDto?> SuggestBestMemberAsync(CreateTaskDto taskDto);
}
