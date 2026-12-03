using PO.Models;

namespace PO.Application.Interfaces;

public interface IOrderDetailsRepository
{
    Task<List<OrderDetails>> GetAllAsync();

    Task<OrderDetails?> GetByIdAsync(int id);

    Task AddAsync(OrderDetails orderDetails);

    Task UpdateAsync(OrderDetails orderDetails);

    Task DeleteAsync(int id);
}