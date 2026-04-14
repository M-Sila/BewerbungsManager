using BewerbungsManager.DTOs.Admin;
using BewerbungsManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BewerbungsManager.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService) => _adminService = adminService;

    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsDto>> GetStats()
    {
        var stats = await _adminService.GetStatsAsync();
        return Ok(stats);
    }

    [HttpGet("users")]
    public async Task<ActionResult<PagedUsersResult>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
    {
        var result = await _adminService.GetUsersPagedAsync(page, pageSize, search);
        return Ok(result);
    }

    [HttpGet("users/{id}")]
    public async Task<ActionResult<AdminUserDetailDto>> GetUser(Guid id)
    {
        var user = await _adminService.GetUserDetailAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost("users/{id}/toggle-active")]
    public async Task<ActionResult<AdminUserListDto?>> ToggleActive(Guid id)
    {
        var user = await _adminService.ToggleUserActiveAsync(id);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpPost("users/{id}/change-role")]
    public async Task<ActionResult<AdminUserListDto?>> ChangeRole(Guid id, [FromBody] ChangeRoleRequest request)
    {
        var user = await _adminService.ChangeUserRoleAsync(id, request.Role);
        return user == null ? NotFound() : Ok(user);
    }

    [HttpGet("audit-logs")]
    public async Task<ActionResult<PagedAuditLogsResult>> GetAuditLogs([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _adminService.GetAuditLogsPagedAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("ai-stats")]
    public async Task<ActionResult<AiStatsDto>> GetAiStats()
    {
        var stats = await _adminService.GetAiStatsAsync();
        return Ok(stats);
    }
}

public record ChangeRoleRequest(string Role);
