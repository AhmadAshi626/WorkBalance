using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface ITeamService
{
    Task<List<TeamDto>> GetAllTeamsAsync();
    Task<TeamDto?> GetTeamByIdAsync(int id);
    Task<TeamDto> CreateTeamAsync(CreateTeamDto dto);
    Task<bool> AssignLeaderAsync(int teamId, int leaderId);
    Task<bool> AssignMemberAsync(int userId, int teamId);
    Task<TeamDto?> GetTeamByLeaderIdAsync(int leaderId);
}