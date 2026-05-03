using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Domain.Entities;
using WorkBalance.Domain.Enums;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class ChangeRequestService : IChangeRequestService
{
    private readonly AppDbContext _context;
    private readonly INotificationService _notificationService;

    public ChangeRequestService(AppDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    private ChangeRequestResponseDto MapToDto(ChangeRequest c)
    {
        return new ChangeRequestResponseDto
        {
            Id = c.Id,
            TaskId = c.TaskId,
            TaskTitle = c.Task?.Title ?? "",
            RequestedByName = c.RequestedBy?.FullName ?? "",
            Type = c.Type,
            OldValue = c.OldValue,
            NewValue = c.NewValue,
            Status = c.Status.ToString(),
            CreatedAt = c.CreatedAt
        };
    }

    public async Task<ChangeRequestResponseDto?> CreateChangeRequestAsync(CreateChangeRequestDto dto, int requestedById)
    {
        var task = await _context.Tasks
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == dto.TaskId);

        if (task == null) return null;

        var changeRequest = new ChangeRequest
        {
            TaskId = dto.TaskId,
            RequestedById = requestedById,
            Type = dto.Type,
            OldValue = dto.OldValue,
            NewValue = dto.NewValue,
            Status = ChangeRequestStatus.Pending
        };

        _context.ChangeRequests.Add(changeRequest);
        await _context.SaveChangesAsync();

        var leaders = await _context.Users
            .Where(u => u.Role == UserRole.Leader || u.Role == UserRole.Admin)
            .ToListAsync();

        foreach (var leader in leaders)
        {
            await _notificationService.CreateNotificationAsync(
                leader.Id,
                $"New change request for task: {task.Title}");
        }

        return new ChangeRequestResponseDto
        {
            Id = changeRequest.Id,
            TaskId = changeRequest.TaskId,
            TaskTitle = task.Title,
            RequestedByName = task.AssignedUser?.FullName ?? "",
            Type = changeRequest.Type,
            OldValue = changeRequest.OldValue,
            NewValue = changeRequest.NewValue,
            Status = changeRequest.Status.ToString(),
            CreatedAt = changeRequest.CreatedAt
        };
    }

    public async Task<List<ChangeRequestResponseDto>> GetAllChangeRequestsAsync()
    {
        var requests = await _context.ChangeRequests
            .Include(c => c.Task)
            .Include(c => c.RequestedBy)
            .ToListAsync();

        return requests.Select(MapToDto).ToList();
    }

    public async Task<List<ChangeRequestResponseDto>> GetMyChangeRequestsAsync(int userId)
    {
        var requests = await _context.ChangeRequests
            .Include(c => c.Task)
            .Include(c => c.RequestedBy)
            .Where(c => c.RequestedById == userId)
            .ToListAsync();

        return requests.Select(MapToDto).ToList();
    }

    public async Task<ChangeRequestResponseDto?> ReviewChangeRequestAsync(int id, ReviewChangeRequestDto dto, int reviewedById)
    {
        var changeRequest = await _context.ChangeRequests
            .Include(c => c.Task)
            .Include(c => c.RequestedBy)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (changeRequest == null) return null;

        changeRequest.Status = Enum.Parse<ChangeRequestStatus>(dto.Status);
        changeRequest.ReviewedById = reviewedById;

        if (changeRequest.Status == ChangeRequestStatus.Approved)
        {
            var task = await _context.Tasks.FindAsync(changeRequest.TaskId);
            if (task != null)
            {
                if (changeRequest.Type == "ChangeDueDate")
                    task.DueDate = DateTime.Parse(changeRequest.NewValue);
                else if (changeRequest.Type == "IncreaseEffort")
                {
                    task.EstimatedHours = int.Parse(changeRequest.NewValue);
                    task.Weight = task.EstimatedHours
                        * (task.Complexity switch { Domain.Enums.TaskComplexity.Simple => 1.0, Domain.Enums.TaskComplexity.Complex => 2.0, _ => 1.5 })
                        * (task.Priority switch { Domain.Enums.TaskPriority.Low => 1.0, Domain.Enums.TaskPriority.High => 1.5, Domain.Enums.TaskPriority.Critical => 2.0, _ => 1.2 });
                }
            }
        }

        await _context.SaveChangesAsync();

        await _notificationService.CreateNotificationAsync(
            changeRequest.RequestedById,
            $"Your change request for task '{changeRequest.Task?.Title}' was {dto.Status}.");

        return MapToDto(changeRequest);
    }
}