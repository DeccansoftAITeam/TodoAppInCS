using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Controllers;

/// <summary>Simple liveness probe.</summary>
[ApiController]
[Route("api")]
public class HealthController : ControllerBase
{
    /// <summary>Returns a simple status payload for uptime checks.</summary>
    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok" });
}