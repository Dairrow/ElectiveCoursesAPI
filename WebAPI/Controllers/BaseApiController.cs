using Microsoft.AspNetCore.Mvc;

namespace ElectiveCourses.WebApi.Controllers
{
    [ApiController]
    [Produces("application/json")]
    public abstract class BaseApiController : ControllerBase
    {
        protected IActionResult NotFound(string message)
        {
            return NotFound(new { message });
        }

        protected IActionResult BadRequest(string message)
        {
            return BadRequest(new { message });
        }
    }
}