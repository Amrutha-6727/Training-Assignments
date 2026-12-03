using Microsoft.EntityFrameworkCore;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Order>> GetAllAsync() => _context.Orders
        .AsNoTracking()
        .Include(order => order.Customer)
        .Include(order => order.Shipper)
        .Include(order => order.Invoice)
        .Include(order => order.OrderDetails)
            .ThenInclude(details => details.Product)
        .ToListAsync();

    public Task<Order?> GetByIdAsync(int id) => _context.Orders
        .AsNoTracking()
        .Include(order => order.Customer)
        .Include(order => order.Shipper)
        .Include(order => order.Invoice)
        .Include(order => order.OrderDetails)
            .ThenInclude(details => details.Product)
        .FirstOrDefaultAsync(order => order.OrderId == id);

    public async Task AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var order = await _context.Orders.FindAsync(id);
        if (order is null)
        {
            return;
        }

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();
    }
}
