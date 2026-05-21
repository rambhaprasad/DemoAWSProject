using Microsoft.AspNetCore.Mvc;

namespace DemoAwsProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
     [HttpGet("{name}")]
    public IActionResult Get()
    {
        return Ok($"Hello ");
    }
}