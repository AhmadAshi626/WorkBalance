using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _userService.GetAllUsersAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _userService.GetUserByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPut("{userId}/team/{teamId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignToTeam(int userId, int teamId)
    {
        var result = await _userService.AssignUserToTeamAsync(userId, teamId);
        if (!result) return NotFound();
        return Ok("User assigned to team.");
    }

    [HttpPut("{userId}/role")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateRole(int userId, [FromBody] UpdateRoleDto dto)
    {
        var result = await _userService.UpdateUserRoleAsync(userId, dto.Role);
        if (!result) return NotFound();
        return Ok("Role updated.");
    }

    [HttpPut("{userId}/deactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Deactivate(int userId)
    {
        var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _userService.DeactivateUserAsync(userId, adminId);
        if (!result) return BadRequest("Cannot deactivate this user.");
        return Ok("User deactivated.");
    }

    [HttpPut("{userId}/reactivate")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reactivate(int userId)
    {
        var result = await _userService.ReactivateUserAsync(userId);
        if (!result) return NotFound();
        return Ok("User reactivated.");
    }
}