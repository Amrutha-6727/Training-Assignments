using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ShippersController : ControllerBase
{
    private readonly ShipperService _service;

    public ShippersController(ShipperService service)
    {
        _service = service;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Shipper>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Shipper>>> GetShippers() => Ok(await _service.GetAllAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Shipper), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Shipper>> GetShipper(int id)
    {
        var shipper = await _service.GetByIdAsync(id);
        return shipper is null ? NotFound() : Ok(shipper);
    }

    [HttpPost]
    [ProducesResponseType(typeof(Shipper), StatusCodes.Status201Created)]
    public async Task<ActionResult<Shipper>> Post(Shipper shipper)
    {
        await _service.AddAsync(shipper);
        return CreatedAtAction(nameof(GetShipper), new { id = shipper.ShipperId }, shipper);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Put(int id, Shipper shipper)
    {
        if (id != shipper.ShipperId)
        {
            return BadRequest("Shipper ID mismatch.");
        }

        if (await _service.GetByIdAsync(id) is null)
        {
            return NotFound();
        }

        await _service.UpdateAsync(shipper);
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
