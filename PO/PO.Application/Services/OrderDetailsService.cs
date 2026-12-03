
using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class OrderDetailsService
{
    private readonly IOrderDetailsRepository _repository;

    public OrderDetailsService(IOrderDetailsRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OrderDetails>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<OrderDetails?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddAsync(OrderDetails details)
    {
        await _repository.AddAsync(details);
    }

    public async Task UpdateAsync(OrderDetails details)
    {
        await _repository.UpdateAsync(details);
    }

    public async Task DeleteAsync(int id)
    {
        await _repository.DeleteAsync(id);
    }
}
