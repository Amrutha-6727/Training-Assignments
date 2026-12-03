using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class OrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Order>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Order?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
    public Task AddAsync(Order order) => _repository.AddAsync(order);
    public Task UpdateAsync(Order order) => _repository.UpdateAsync(order);
    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
}
