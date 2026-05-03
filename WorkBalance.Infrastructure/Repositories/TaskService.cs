using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Domain.Entities;
using WorkBalance.Domain.Enums;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;
    private readonly INotificationService _notificationService;

    public TaskService(AppDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    private double CalculateWeight(int hours, string complexity, string priority)
    {
        var complexityMultiplier = complexity switch
        {
            "Simple" => 1.0,
            "Medium" => 1.5,
            "Complex" => 2.0,
            _ => 1.5
        };

        var priorityMultiplier = priority switch
        {
            "Low" => 1.0,
            "Medium" => 1.2,
            "High" => 1.5,
            "Critical" => 2.0,
            _ => 1.2
        };

        return hours * complexityMultiplier * priorityMultiplier;
    }

    public async Task<TaskResponseDto?> CreateTaskAsync(CreateTaskDto dto, int createdById)
    {
        var assignedUser = await _context.Users.FindAsync(dto.AssignedUserId);
        if (assignedUser == null) return null;

        var task = new TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            AssignedUserId = dto.AssignedUserId,
            CreatedById = createdById,
            Priority = Enum.Parse<TaskPriority>(dto.Priority),
            Complexity = Enum.Parse<TaskComplexity>(dto.Complexity),
            EstimatedHours = dto.EstimatedHours,
            StartDate = dto.StartDate,
            DueDate = dto.DueDate,
            Weight = CalculateWeight(dto.EstimatedHours, dto.Complexity, dto.Priority)
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        await _notificationService.CreateNotificationAsync(
            dto.AssignedUserId,
            $"You have been assigned a new task: {dto.Title}");

        return MapToDto(task, assignedUser.FullName);
    }

    public async Task<List<TaskResponseDto>> GetAllTasksAsync()
    {
        var tasks = await _context.Tasks
            .Include(t => t.AssignedUser)
            .ToListAsync();

        return tasks.Select(t => MapToDto(t, t.AssignedUser?.FullName ?? "")).ToList();
    }

    public async Task<List<TaskResponseDto>> GetTasksByTeamAsync(int teamId)
    {
        var teamMemberIds = await _context.Users
            .Where(u => u.TeamId == teamId)
            .Select(u => u.Id)
            .ToListAsync();

        var tasks = await _context.Tasks
            .Include(t => t.AssignedUser)
            .Where(t => teamMemberIds.Contains(t.AssignedUserId))
            .ToListAsync();

        return tasks.Select(t => MapToDto(t, t.AssignedUser?.FullName ?? "")).ToList();
    }

    public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
    {
        var task = await _context.Tasks
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null) return null;
        return MapToDto(task, task.AssignedUser?.FullName ?? "");
    }

    public async Task<TaskResponseDto?> UpdateTaskStatusAsync(int id, UpdateTaskStatusDto dto)
    {
        var task = await _context.Tasks
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null) return null;

        task.Status = Enum.Parse<WorkBalance.Domain.Enums.TaskStatus>(dto.Status);
        await _context.SaveChangesAsync();

        return MapToDto(task, task.AssignedUser?.FullName ?? "");
    }

    public async Task<bool> AcknowledgeTaskAsync(int id, int userId)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null || task.AssignedUserId != userId) return false;

        task.IsAcknowledged = true;
        task.AcknowledgedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<TaskResponseDto>> GetTasksByUserIdAsync(int userId)
    {
        var tasks = await _context.Tasks
            .Include(t => t.AssignedUser)
            .Where(t => t.AssignedUserId == userId)
            .ToListAsync();

        return tasks.Select(t => MapToDto(t, t.AssignedUser?.FullName ?? "")).ToList();
    }

    private TaskResponseDto MapToDto(TaskItem task, string assignedUserName)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            AssignedUserName = assignedUserName,
            AssignedUserId = task.AssignedUserId,
            Priority = task.Priority.ToString(),
            Complexity = task.Complexity.ToString(),
            EstimatedHours = task.EstimatedHours,
            Weight = task.Weight,
            StartDate = task.StartDate,
            DueDate = task.DueDate,
            Status = task.Status.ToString(),
            IsAcknowledged = task.IsAcknowledged,
            CreatedAt = task.CreatedAt
        };
    }
    public async Task<bool> DeleteTaskAsync(int id)
{
    var task = await _context.Tasks.FindAsync(id);
    if (task == null) return false;
    _context.Tasks.Remove(task);
    await _context.SaveChangesAsync();
    return true;
}
}