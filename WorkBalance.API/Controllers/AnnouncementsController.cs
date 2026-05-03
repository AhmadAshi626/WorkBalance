using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AnnouncementsController : ControllerBase
{
    private readonly IAnnouncementService _announcementService;

    public AnnouncementsController(IAnnouncementService announcementService)
    {
        _announcementService = announcementService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAnnouncements()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (role == "Admin")
        {
            var all = await _announcementService.GetAllAnnouncementsAsync();
            return Ok(all);
        }
        else
        {
            var mine = await _announcementService.GetAnnouncementsForLeaderAsync(userId);
            return Ok(mine);
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreateAnnouncementDto dto)
    {
        var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _announcementService.CreateAnnouncementAsync(dto, adminId);
        return Ok(result);
    }

    [HttpPut("{id}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        await _announcementService.MarkAsReadAsync(id);
        return Ok("Marked as read.");
    }
}