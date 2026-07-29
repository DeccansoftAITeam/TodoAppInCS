using Microsoft.AspNetCore.Mvc;

namespace TodoApi.Controllers;

/// <summary>Simple liveness probe.</summary>
[ApiController]
[Route("api")]
public class HealthController : ControllerBase
{
    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok" });
}