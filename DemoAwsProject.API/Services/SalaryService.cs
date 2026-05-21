namespace DemoAwsProject.API.Services;

public class SalaryService
{
    public decimal CalculateSalary(decimal salary)
    {
        if (salary < 0)
        {
            throw new Exception("Salary cannot be negative");
        }

        return salary + 5000;
    }
}