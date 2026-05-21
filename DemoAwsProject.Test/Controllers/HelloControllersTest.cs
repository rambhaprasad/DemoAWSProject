using DemoAwsProject.API.Controllers;
using Microsoft.AspNetCore.Mvc;

namespace DemoAwsProject.Tests;

public class HelloControllerTests
{
    [Fact]
    public void Get_With_Valid_Name_Returns_Ok()
    {
        var controller = new HelloController();

        var result = controller.Get("Rambha");

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public void Get_With_Empty_Name_Returns_BadRequest()
    {
        var controller = new HelloController();

        var result = controller.Get("");

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Get_With_Null_Name_Returns_BadRequest()
    {
        var controller = new HelloController();

        var result = controller.Get(null);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void Get_With_Empty_Name_Returns_Correct_Error()
    {
        var controller = new HelloController();

        var result = controller.Get("") as BadRequestObjectResult;

        Assert.NotNull(result);

        Assert.Equal("Name cannot be empty", result.Value);
    }
}