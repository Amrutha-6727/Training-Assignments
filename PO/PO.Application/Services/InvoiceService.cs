using PO.Application.Interfaces;

using PO.Models;

namespace PO.Application.Services;

public class InvoiceService
{
    private readonly IInvoiceRepository _repository;

    public InvoiceService(IInvoiceRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Invoice>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Invoice?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(Invoice invoice)
    {
        await _repository.AddAsync(invoice);
    }

    public async Task UpdateAsync(Invoice invoice)
    {
        await _repository.UpdateAsync(invoice);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}