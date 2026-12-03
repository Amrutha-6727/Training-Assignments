
using Microsoft.AspNetCore.Mvc;
using PO.Application.Services;
using PO.Models;

namespace PO.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly InvoiceService _invoiceService;

    public InvoicesController(InvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    // GET: api/Invoices
    [HttpGet]
    public async Task<ActionResult<List<Invoice>>> GetInvoices()
    {
        var invoices = await _invoiceService.GetAllAsync();
        return Ok(invoices);
    }

    // GET: api/Invoices/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Invoice>> GetInvoice(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);

        if (invoice == null)
        {
            return NotFound();
        }

        return Ok(invoice);
    }

    // POST: api/Invoices
    [HttpPost]
    public async Task<ActionResult> CreateInvoice(Invoice invoice)
    {
        await _invoiceService.AddAsync(invoice);

        return CreatedAtAction(
            nameof(GetInvoice),
            new { id = invoice.InvoiceId },
            invoice);
    }

    // PUT: api/Invoices/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateInvoice(int id, Invoice invoice)
    {
        if (id != invoice.InvoiceId)
        {
            return BadRequest("Invoice ID mismatch.");
        }

        var existingInvoice = await _invoiceService.GetByIdAsync(id);

        if (existingInvoice == null)
        {
            return NotFound();
        }

        await _invoiceService.UpdateAsync(invoice);

        return NoContent();
    }

    // DELETE: api/Invoices/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteInvoice(int id)
    {
        var invoice = await _invoiceService.GetByIdAsync(id);

        if (invoice == null)
        {
            return NotFound();
        }

        await _invoiceService.DeleteAsync(id);

        return NoContent();
    }
}
