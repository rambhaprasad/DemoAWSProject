using Microsoft.AspNetCore.Mvc;

namespace DemoAwsProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
     [HttpGet("{name}")]
    public IActionResult Get(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return BadRequest("Name cannot be empty");
        }

        return Ok($"Hello {name}");
    }
}