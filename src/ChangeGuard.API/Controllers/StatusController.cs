using Microsoft.AspNetCore.Mvc;
namespace ChangeGuard.API.Controllers;
[ApiController]
[Route("api/status")]
public sealed class StatusController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "available", product = "ChangeGuard AI" });
}
