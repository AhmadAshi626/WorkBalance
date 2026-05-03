using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _context;

    public AnalyticsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<AnalyticsDto> GetAnalyticsAsync()
    {
        var allTasks = await _context.Tasks
            .Include(t => t.AssignedUser)
            .ToListAsync();

        var completedTasks = allTasks
            .Where(t => t.Status == Domain.Enums.TaskStatus.Done)
            .ToList();

        var weeklyTrends = allTasks
            .GroupBy(t => $"{t.StartDate.Year}-W{System.Globalization.ISOWeek.GetWeekOfYear(t.StartDate)}")
            .Select(g => new WeeklyWorkloadDto
            {
                Week = g.Key,
                TotalWeight = g.Sum(t => t.Weight),
                TotalTasks = g.Count()
            })
            .OrderBy(w => w.Week)
            .ToList();

        var memberProductivity = allTasks
    .GroupBy(t => t.AssignedUser?.FullName ?? "Unknown")
    .Select(g => new MemberProductivityDto
    {
        FullName = g.Key,
        TasksCompleted = g.Count(t => t.Status == Domain.Enums.TaskStatus.Done),
        TotalTasksAssigned = g.Count(),
        TotalWeight = g.Sum(t => t.Weight),
        CompletionRate = g.Count() > 0
            ? Math.Round((double)g.Count(t => t.Status == Domain.Enums.TaskStatus.Done) / g.Count() * 100, 2)
            : 0
    })
    .ToList();

        return new AnalyticsDto
        {
            WeeklyTrends = weeklyTrends,
            MemberProductivity = memberProductivity,
            TotalTasksCompleted = completedTasks.Count,
            AverageCompletionWeight = completedTasks.Any()
                ? Math.Round(completedTasks.Average(t => t.Weight), 2)
                : 0
        };
    }
}
