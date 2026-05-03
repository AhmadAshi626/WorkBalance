using Microsoft.EntityFrameworkCore;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;
using WorkBalance.Domain.Enums;
using WorkBalance.Infrastructure.Persistence;

namespace WorkBalance.Infrastructure.Repositories;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    private UserDto MapToDto(Domain.Entities.User u) => new UserDto
    {
        Id = u.Id,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role.ToString(),
        TeamId = u.TeamId,
        IsActive = u.IsActive
    };

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        var users = await _context.Users.ToListAsync();
        return users.Select(MapToDto).ToList();
    }

    public async Task<UserDto?> GetUserByIdAsync(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;
        return MapToDto(user);
    }

    public async Task<bool> AssignUserToTeamAsync(int userId, int teamId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;
        user.TeamId = teamId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateUserRoleAsync(int userId, string role)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;
        user.Role = Enum.Parse<UserRole>(role);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<UserDto>> GetUsersByTeamIdAsync(int teamId)
    {
        var users = await _context.Users
            .Where(u => u.TeamId == teamId && u.IsActive)
            .ToListAsync();
        return users.Select(MapToDto).ToList();
    }

    public async Task<List<UserDto>> GetLeadersAsync()
    {
        var leaders = await _context.Users
            .Where(u => u.Role == UserRole.Leader && u.IsActive)
            .ToListAsync();
        return leaders.Select(MapToDto).ToList();
    }

    public async Task<bool> DeactivateUserAsync(int userId, int requestingAdminId)
    {
        if (userId == requestingAdminId) return false;
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;
        user.IsActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReactivateUserAsync(int userId)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null) return false;
        user.IsActive = true;
        await _context.SaveChangesAsync();
        return true;
    }
}