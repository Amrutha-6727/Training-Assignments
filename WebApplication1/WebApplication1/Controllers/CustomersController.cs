
using FirstApiExample.Models;
using Microsoft.AspNetCore.Mvc;

namespace FirstApiExample.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly List<Customer> _customers;
    public CustomersController()
    {
        _customers = new List<Customer>
        {
            new () {CustomerId = 1001, contactName = "John Mark", city = "London" },
            new  (){CustomerId = 1002, contactName = "Manish Sharma", city = "pune" },
            new () {CustomerId = 1003, contactName = "Alisha C", city = "Chicago" },
            new () {CustomerId = 1004, contactName = "Anjali ", city = "Berlin" }
        };
    }
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [HttpGet]
    public ActionResult Get()
    {
        if (_customers.Count > 0)
        {
            return Ok(_customers);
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
        var customer = _customers.Find(c => c.CustomerId == id);

        if (customer != null)
        {
            return Ok(customer);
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
        var customers = _customers
            .Where(c => c.city.Equals(city, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (customers.Count > 0)
        {
            return Ok(customers);
        }
        else
        {
            return NoContent();
        }
    }
}