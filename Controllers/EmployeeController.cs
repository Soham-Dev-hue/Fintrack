using FinTrack.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace FinTrack.Api.Controllers
{
    public class EmployeeController : Controller
    {
        [Route("api/[controller]")]


        [HttpGet("/")]
        public IActionResult GetEmployees()
        {
            var employees = new List<Employee>
{
    new Employee
    {
        Id = 1,
        Name = "Soham",
        Salary = 25000
    },
    new Employee
    {
        Id = 2,
        Name = "Rahul",
        Salary = 45000
    },
    new Employee
    {
        Id = 3,
        Name = "Priya",
        Salary = 60000
    }
};

            return Ok(employees);
        }
    }
}
