using BewerbungsManager.DTOs.Applications;
using BewerbungsManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BewerbungsManager.Controllers;

[ApiController]
[Route("api/applications")]
[Authorize]
public class ApplicationsController : ControllerBase
{
    private readonly ApplicationService _applicationService;

    public ApplicationsController(ApplicationService applicationService) => _applicationService = applicationService;

    private Guid UserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<PagedResult<ApplicationDto>>> GetAll([FromQuery] ApplicationListQuery query)
    {
        var result = await _applicationService.GetApplicationsAsync(UserId, query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApplicationDetailDto>> GetById(Guid id)
    {
        var app = await _applicationService.GetApplicationByIdAsync(UserId, id);
        return app == null ? NotFound() : Ok(app);
    }

    [HttpPost]
    public async Task<ActionResult<ApplicationDetailDto>> Create([FromBody] CreateApplicationRequest request)
    {
        var app = await _applicationService.CreateApplicationAsync(UserId, request);
        return CreatedAtAction(nameof(GetById), new { id = app.Id }, app);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApplicationDetailDto>> Update(Guid id, [FromBody] UpdateApplicationRequest request)
    {
        var app = await _applicationService.UpdateApplicationAsync(UserId, id, request);
        return app == null ? NotFound() : Ok(app);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _applicationService.DeleteApplicationAsync(UserId, id);
        return success ? NoContent() : NotFound();
    }
}
