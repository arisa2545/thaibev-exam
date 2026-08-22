using Microsoft.AspNetCore.Mvc;

namespace ExamApi.Controllers;

/// <summary>
/// Endpoint สำหรับตรวจว่า API ทำงานอยู่
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new
    {
        status = "ok",
        service = "Exam Management API",
        timestamp = DateTime.Now
    });
}
