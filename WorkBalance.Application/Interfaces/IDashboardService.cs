using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetDashboardAsync(DateTime weekStart, DateTime weekEnd);
    Task<DashboardDto> GetTeamDashboardAsync(int teamId, DateTime weekStart, DateTime weekEnd);
    Task<MemberWorkloadDto?> GetMemberWorkloadAsync(int userId, DateTime weekStart, DateTime weekEnd);
}