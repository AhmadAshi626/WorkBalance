using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkBalance.Application.DTOs;
using WorkBalance.Application.Interfaces;

namespace WorkBalance.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ITeamService _teamService;

    public TasksController(ITaskService taskService, ITeamService teamService)
    {
        _taskService = taskService;
        _teamService = teamService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        if (role == "Admin")
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }
        else if (role == "Leader")
        {
            var team = await _teamService.GetTeamByLeaderIdAsync(userId);
            if (team == null) return Ok(new List<TaskResponseDto>());
            var tasks = await _taskService.GetTasksByTeamAsync(team.Id);
            return Ok(tasks);
        }
        else
        {
            var tasks = await _taskService.GetTasksByUserIdAsync(userId);
            return Ok(tasks);
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var task = await _taskService.GetTaskByIdAsync(id);
        if (task == null) return NotFound();
        return Ok(task);
    }

    [HttpPost]
    [Authorize(Roles = "Leader")]
    public async Task<IActionResult> Create(CreateTaskDto dto)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _taskService.CreateTaskAsync(dto, userId);
        if (result == null) return BadRequest("Assigned user not found.");
        return Ok(result);
    }

    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateTaskStatusDto dto)
    {
        var result = await _taskService.UpdateTaskStatusAsync(id, dto);
        if (result == null) return NotFound();
        return Ok(result);
    }

    [HttpPut("{id}/acknowledge")]
    public async Task<IActionResult> Acknowledge(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var result = await _taskService.AcknowledgeTaskAsync(id, userId);
        if (!result) return BadRequest("Task not found or not assigned to you.");
        return Ok("Task acknowledged.");
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(int userId)
    {
        var tasks = await _taskService.GetTasksByUserIdAsync(userId);
        return Ok(tasks);
    }
    [HttpDelete("{id}")]
[Authorize(Roles = "Admin,Leader")]
public async Task<IActionResult> Delete(int id)
{
    var task = await _taskService.DeleteTaskAsync(id);
    if (!task) return NotFound();
    return Ok("Task deleted.");
}
}