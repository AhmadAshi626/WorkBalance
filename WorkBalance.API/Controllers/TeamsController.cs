using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _teamService.GetAllTeamsAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _teamService.GetTeamByIdAsync(id);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpGet("my-team")]
    [Authorize(Roles = "Leader")]
    public async Task<IActionResult> GetMyTeam()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _teamService.GetTeamByLeaderIdAsync(userId);
        if (result == null) return NotFound("You are not assigned to any team.");
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateTeamDto dto)
    {
        var result = await _teamService.CreateTeamAsync(dto);
        return Ok(result);
    }

    [HttpPut("{teamId}/leader/{leaderId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignLeader(int teamId, int leaderId)
    {
        var result = await _teamService.AssignLeaderAsync(teamId, leaderId);
        if (!result) return NotFound();
        return Ok("Leader assigned.");
    }

    [HttpPut("{teamId}/member/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AssignMember(int teamId, int userId)
    {
        var result = await _teamService.AssignMemberAsync(userId, teamId);
        if (!result) return NotFound();
        return Ok("Member assigned to team.");
    }
}