using DemoAwsProject.API.Services;

namespace DemoAwsProject.Tests.Services;

public class SalaryServiceTests
{
    [Fact]
    public void CalculateSalary_Returns_Correct_Salary()
    {
        // Arrange
        var service = new SalaryService();

        // Act
        var result = service.CalculateSalary(10000);

        // Assert
        Assert.Equal(15000, result);
    }
      [Fact]
    public void CalculateSalary_With_Negative_Salary_Throws_Exception()
    {
        // Arrange
        var service = new SalaryService();

        // Act & Assert
        var exception = Assert.Throws<Exception>(() =>
        {
            service.CalculateSalary(-1000);
        });

        Assert.Equal("Salary cannot be negative", exception.Message);
    }
    [Fact]
public void CalculateSalary_Test()
{
    // Arrange
    var service = new SalaryService();

    Console.WriteLine("Starting salary calculation test");

    // Act
    var result = service.CalculateSalary(10000);

    Console.WriteLine($"Calculated Salary: {result}");

    // Assert
    Assert.Equal(15000, result);
}
}