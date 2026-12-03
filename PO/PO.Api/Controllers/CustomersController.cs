
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PO.Application.Common;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CustomersController : ControllerBase
{
    private readonly CustomersService _customerService;

    public CustomersController(CustomersService customerService)
    {
        _customerService = customerService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<Customer>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<Customer>>> GetCustomers(
        [FromQuery, Range(1, int.MaxValue)] int pageNumber = 1,
        [FromQuery, Range(1, 100)] int pageSize = 10,
        [FromQuery] string sortBy = "CustomerId",
        [FromQuery] bool sortDescending = false)
    {
        try
        {
            return Ok(await _customerService.GetCustomersAsync(pageNumber, pageSize, sortBy, sortDescending));
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { exception.Message });
        }
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Customer), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Customer>> GetCustomer(int id)
    {
        var customer = await _customerService.GetCustomerById(id);
        return customer is null ? NotFound() : Ok(customer);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Customer), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Customer>> Post(Customer customer)
    {
        await _customerService.AddCustomer(customer);
        return CreatedAtAction(nameof(GetCustomer), new { id = customer.CustomerId }, customer);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, Customer customer)
    {
        if (id != customer.CustomerId)
        {
            return BadRequest("Customer ID mismatch.");
        }

        if (await _customerService.GetCustomerById(id) is null)
        {
            return NotFound();
        }

        await _customerService.UpdateCustomer(customer);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _customerService.GetCustomerById(id) is null)
        {
            return NotFound();
        }

        await _customerService.DeleteCustomer(id);
        return NoContent();
    }
}


