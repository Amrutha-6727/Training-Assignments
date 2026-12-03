using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class OrderDetailsController : ControllerBase
{
    private readonly OrderDetailsService _service;

    public OrderDetailsController(OrderDetailsService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<OrderDetails>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<OrderDetails>>> GetOrderDetails() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(OrderDetails), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDetails>> GetOrderDetail(int id)
    {
        var details = await _service.GetByIdAsync(id);
        return details is null ? NotFound() : Ok(details);
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderDetails), StatusCodes.Status201Created)]
    public async Task<ActionResult<OrderDetails>> Post(OrderDetails details)
    {
        await _service.AddAsync(details);
        return CreatedAtAction(nameof(GetOrderDetail), new { id = details.OrderDetailsId }, details);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, OrderDetails details)
    {
        if (id != details.OrderDetailsId)
        {
            return BadRequest("Order details ID mismatch.");
        }

        if (await _service.GetByIdAsync(id) is null)
        {
            return NotFound();
        }

        await _service.UpdateAsync(details);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _service.GetByIdAsync(id) is null)
        {
            return NotFound();
        }

        await _service.DeleteAsync(id);
        return NoContent();
    }
}
