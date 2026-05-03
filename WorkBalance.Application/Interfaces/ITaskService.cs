using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponseDto?> CreateTaskAsync(CreateTaskDto dto, int createdById);
    Task<List<TaskResponseDto>> GetAllTasksAsync();
    Task<List<TaskResponseDto>> GetTasksByTeamAsync(int teamId);
    Task<TaskResponseDto?> GetTaskByIdAsync(int id);
    Task<TaskResponseDto?> UpdateTaskStatusAsync(int id, UpdateTaskStatusDto dto);
    Task<bool> AcknowledgeTaskAsync(int id, int userId);
    Task<List<TaskResponseDto>> GetTasksByUserIdAsync(int userId);
    Task<bool> DeleteTaskAsync(int id);
}