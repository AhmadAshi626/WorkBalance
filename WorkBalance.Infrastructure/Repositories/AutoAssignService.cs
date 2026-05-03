using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class AutoAssignService : IAutoAssignService
{
    private readonly AppDbContext _context;

    public AutoAssignService(AppDbContext context)
    {
        _context = context;
    }

    private string GetWorkloadStatus(double totalWeight)
    {
        if (totalWeight <= 15) return "Available";
        if (totalWeight <= 25) return "Moderate";
        return "Overloaded";
    }

    public async Task<AutoAssignSuggestionDto?> SuggestBestMemberAsync(CreateTaskDto taskDto)
    {
        var users = await _context.Users
            .Where(u => u.Role == Domain.Enums.UserRole.Member)
            .ToListAsync();

        if (!users.Any()) return null;

        var now = DateTime.UtcNow;
        var weekStart = now.AddDays(-(int)now.DayOfWeek);
        var weekEnd = weekStart.AddDays(7);

        var userWeights = new List<(Domain.Entities.User User, double Weight)>();

        foreach (var user in users)
        {
            var tasks = await _context.Tasks
                .Where(t => t.AssignedUserId == user.Id &&
                            t.StartDate >= weekStart &&
                            t.DueDate <= weekEnd)
                .ToListAsync();

            var totalWeight = tasks.Sum(t => t.Weight);
            userWeights.Add((user, totalWeight));
        }

        var best = userWeights.OrderBy(u => u.Weight).First();

        return new AutoAssignSuggestionDto
        {
            UserId = best.User.Id,
            FullName = best.User.FullName,
            CurrentWeekWeight = best.Weight,
            Status = GetWorkloadStatus(best.Weight),
            Reason = $"{best.User.FullName} has the lowest workload this week with a weight of {best.Weight}."
        };
    }
}
