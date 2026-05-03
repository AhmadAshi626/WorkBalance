using WorkBalance.Application.DTOs;

namespace WorkBalance.Application.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<bool> AssignUserToTeamAsync(int userId, int teamId);
    Task<bool> UpdateUserRoleAsync(int userId, string role);
    Task<List<UserDto>> GetUsersByTeamIdAsync(int teamId);
    Task<List<UserDto>> GetLeadersAsync();
    Task<bool> DeactivateUserAsync(int userId, int requestingAdminId);
    Task<bool> ReactivateUserAsync(int userId);
}