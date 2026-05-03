using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    private string GetWorkloadStatus(double totalWeight)
    {
        if (totalWeight <= 15) return "Available";
        if (totalWeight <= 25) return "Moderate";
        return "Overloaded";
    }

    private TaskResponseDto MapTask(Domain.Entities.TaskItem t, string userName)
    {
        return new TaskResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            AssignedUserName = userName,
            AssignedUserId = t.AssignedUserId,
            Priority = t.Priority.ToString(),
            Complexity = t.Complexity.ToString(),
            EstimatedHours = t.EstimatedHours,
            Weight = t.Weight,
            StartDate = t.StartDate,
            DueDate = t.DueDate,
            Status = t.Status.ToString(),
            IsAcknowledged = t.IsAcknowledged,
            CreatedAt = t.CreatedAt
        };
    }

    private async Task<MemberWorkloadDto> BuildMemberWorkload(Domain.Entities.User user, DateTime weekStart, DateTime weekEnd)
    {
        var tasks = await _context.Tasks
            .Where(t => t.AssignedUserId == user.Id &&
                        t.StartDate >= weekStart &&
                        t.DueDate <= weekEnd)
            .ToListAsync();

        var totalWeight = tasks.Sum(t => t.Weight);
        var totalHours = tasks.Sum(t => t.EstimatedHours);

        return new MemberWorkloadDto
        {
            UserId = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            TotalTasks = tasks.Count,
            TotalHours = totalHours,
            TotalWeight = totalWeight,
            Status = GetWorkloadStatus(totalWeight),
            Tasks = tasks.Select(t => MapTask(t, user.FullName)).ToList()
        };
    }

    public async Task<DashboardDto> GetDashboardAsync(DateTime weekStart, DateTime weekEnd)
    {
       var users = await _context.Users.Where(u => u.IsActive).ToListAsync();
        var members = new List<MemberWorkloadDto>();

        foreach (var user in users)
            members.Add(await BuildMemberWorkload(user, weekStart, weekEnd));

        return new DashboardDto
        {
            Members = members,
            TotalTasks = members.Sum(m => m.TotalTasks),
            TotalWeight = members.Sum(m => m.TotalWeight),
            OverloadedCount = members.Count(m => m.Status == "Overloaded"),
            AvailableCount = members.Count(m => m.Status == "Available")
        };
    }

    public async Task<DashboardDto> GetTeamDashboardAsync(int teamId, DateTime weekStart, DateTime weekEnd)
    {
        var team = await _context.Teams
            .Include(t => t.Members)
            .FirstOrDefaultAsync(t => t.Id == teamId);

        if (team == null) return new DashboardDto();

        var members = new List<MemberWorkloadDto>();
        foreach (var user in team.Members)
            members.Add(await BuildMemberWorkload(user, weekStart, weekEnd));

        return new DashboardDto
        {
            Members = members,
            TotalTasks = members.Sum(m => m.TotalTasks),
            TotalWeight = members.Sum(m => m.TotalWeight),
            OverloadedCount = members.Count(m => m.Status == "Overloaded"),
            AvailableCount = members.Count(m => m.Status == "Available")
        };
    }

    public async Task<MemberWorkloadDto?> GetMemberWorkloadAsync(int userId, DateTime weekStart, DateTime weekEnd)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return null;
        return await BuildMemberWorkload(user, weekStart, weekEnd);
    }
}