using FirstApiExample.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FirstApiExample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EmployeesController : ControllerBase
{
    private readonly List<Employee> _employees;
    public EmployeesController()
    {
        _employees = new List<Employee>
        {
            new () {EmployeeId = 1, EmployeeName = "John Mark", city = "London", state = "England", country = "UK" },
            new  (){EmployeeId = 2, EmployeeName = "Manish Sharma", city = "pune", state = "Maharashtra", country = "India" },
            new () {EmployeeId = 3, EmployeeName = "Alisha C", city = "Chicago", state = "Illinois", country = "USA" },
            new () {EmployeeId = 4, EmployeeName = "Anjali ", city = "Berlin", state = "Berlin", country = "Germany" }
        };
    }
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public ActionResult Get()
    {
        if (_employees.Count > 0)
        {
            return Ok(_employees);
        }
        else
        {
            return NoContent();
        }
    }



    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("{id:int}")]
    public ActionResult Get(int id)
    {
        var employee = _employees.Find(e => e.EmployeeId == id);

        if (employee != null)
        {
            return Ok(employee);
        }
        else
        {
            return NotFound();
        }
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet("city/{city}")]
    public ActionResult Get(string city)
    {
        var employees = _employees
            .Where(e => e.city.Equals(city, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (employees.Count > 0)
        {
            return Ok(employees);
        }
        else
        {
            return NoContent();
        }
    }

}
