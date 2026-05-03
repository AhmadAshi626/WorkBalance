using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;
    private readonly ITeamService _teamService;

    public DashboardController(IDashboardService dashboardService, ITeamService teamService)
    {
        _dashboardService = dashboardService;
        _teamService = teamService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard([FromQuery] DateTime weekStart, [FromQuery] DateTime weekEnd)
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (role == "Admin")
        {
            var result = await _dashboardService.GetDashboardAsync(weekStart, weekEnd);
            return Ok(result);
        }
        else if (role == "Leader")
        {
            var team = await _teamService.GetTeamByLeaderIdAsync(userId);
            if (team == null) return Ok(new { members = new List<object>(), totalTasks = 0, totalWeight = 0, overloadedCount = 0, availableCount = 0 });
            var result = await _dashboardService.GetTeamDashboardAsync(team.Id, weekStart, weekEnd);
            return Ok(result);
        }
        else
        {
            var result = await _dashboardService.GetMemberWorkloadAsync(userId, weekStart, weekEnd);
            return Ok(result);
        }
    }

    [HttpGet("member/{userId}")]
    public async Task<IActionResult> GetMemberWorkload(int userId, [FromQuery] DateTime weekStart, [FromQuery] DateTime weekEnd)
    {
        var result = await _dashboardService.GetMemberWorkloadAsync(userId, weekStart, weekEnd);
        if (result == null) return NotFound();
        return Ok(result);
    }
}