using Microsoft.AspNetCore.Mvc;

namespace BewerbungsManager.Controllers;

[ApiController]
public class HealthController : ControllerBase
{
    [HttpGet("api/healthz")]
    public IActionResult HealthCheck() => Ok(new { status = "healthy" });
}
