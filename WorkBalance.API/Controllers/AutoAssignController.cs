using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Leader")]
public class AutoAssignController : ControllerBase
{
    private readonly IAutoAssignService _autoAssignService;

    public AutoAssignController(IAutoAssignService autoAssignService)
    {
        _autoAssignService = autoAssignService;
    }

    [HttpPost("suggest")]
    public async Task<IActionResult> Suggest(CreateTaskDto dto)
    {
        var result = await _autoAssignService.SuggestBestMemberAsync(dto);
        if (result == null) return NotFound("No members found.");
        return Ok(result);
    }
}
