using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Domain.Entities;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class TeamService : ITeamService
{
    private readonly AppDbContext _context;

    public TeamService(AppDbContext context)
    {
        _context = context;
    }

    private string GetWorkloadStatus(double totalWeight)
    {
        if (totalWeight <= 15) return "Available";
        if (totalWeight <= 25) return "Moderate";
        return "Overloaded";
    }

    public async Task<List<TeamDto>> GetAllTeamsAsync()
    {
        var teams = await _context.Teams
            .Include(t => t.Leader)
            .Include(t => t.Members)
            .ToListAsync();

        var result = new List<TeamDto>();
        foreach (var team in teams)
        {
            var memberIds = team.Members.Select(m => m.Id).ToList();
            var totalWeight = await _context.Tasks
                .Where(t => memberIds.Contains(t.AssignedUserId))
                .SumAsync(t => t.Weight);

            result.Add(new TeamDto
            {
                Id = team.Id,
                Name = team.Name,
                Description = team.Description,
                LeaderId = team.LeaderId,
                LeaderName = team.Leader?.FullName ?? "Unassigned",
                MemberCount = team.Members.Count,
                TotalWeight = totalWeight,
                Status = GetWorkloadStatus(totalWeight)
            });
        }
        return result;
    }

    public async Task<TeamDto?> GetTeamByIdAsync(int id)
    {
        var team = await _context.Teams
            .Include(t => t.Leader)
            .Include(t => t.Members)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (team == null) return null;

        var memberIds = team.Members.Select(m => m.Id).ToList();
        var totalWeight = await _context.Tasks
            .Where(t => memberIds.Contains(t.AssignedUserId))
            .SumAsync(t => t.Weight);

        return new TeamDto
        {
            Id = team.Id,
            Name = team.Name,
            Description = team.Description,
            LeaderId = team.LeaderId,
            LeaderName = team.Leader?.FullName ?? "Unassigned",
            MemberCount = team.Members.Count,
            TotalWeight = totalWeight,
            Status = GetWorkloadStatus(totalWeight)
        };
    }

    public async Task<TeamDto> CreateTeamAsync(CreateTeamDto dto)
    {
        var team = new Team
        {
            Name = dto.Name,
            Description = dto.Description,
            LeaderId = dto.LeaderId
        };
        _context.Teams.Add(team);
        await _context.SaveChangesAsync();

        return new TeamDto
        {
            Id = team.Id,
            Name = team.Name,
            Description = team.Description,
            LeaderId = team.LeaderId,
            LeaderName = "",
            MemberCount = 0,
            TotalWeight = 0,
            Status = "Available"
        };
    }

    public async Task<bool> AssignLeaderAsync(int teamId, int leaderId)
    {
        var team = await _context.Teams.FindAsync(teamId);
        if (team == null) return false;
        team.LeaderId = leaderId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> AssignMemberAsync(int userId, int teamId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;
        user.TeamId = teamId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<TeamDto?> GetTeamByLeaderIdAsync(int leaderId)
    {
        var team = await _context.Teams
            .Include(t => t.Leader)
            .Include(t => t.Members)
            .FirstOrDefaultAsync(t => t.LeaderId == leaderId);

        if (team == null) return null;
        return await GetTeamByIdAsync(team.Id);
    }
}