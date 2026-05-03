using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ChangeRequestsController : ControllerBase
{
    private readonly IChangeRequestService _changeRequestService;

    public ChangeRequestsController(IChangeRequestService changeRequestService)
    {
        _changeRequestService = changeRequestService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (role == "Admin" || role == "Leader")
        {
            var all = await _changeRequestService.GetAllChangeRequestsAsync();
            return Ok(all);
        }
        else
        {
            var mine = await _changeRequestService.GetMyChangeRequestsAsync(userId);
            return Ok(mine);
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateChangeRequestDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _changeRequestService.CreateChangeRequestAsync(dto, userId);
        if (result == null) return BadRequest("Task not found.");
        return Ok(result);
    }

    [HttpPut("{id}/review")]
    [Authorize(Roles = "Admin,Leader")]
    public async Task<IActionResult> Review(int id, ReviewChangeRequestDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _changeRequestService.ReviewChangeRequestAsync(id, dto, userId);
        if (result == null) return NotFound();
        return Ok(result);
    }
}