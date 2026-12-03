using Microsoft.EntityFrameworkCore;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class OrderDetailsRepository : IOrderDetailsRepository
{
    private readonly AppDbContext _context;

    public OrderDetailsRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get all order details
    public async Task<List<OrderDetails>> GetAllAsync()
    {
        return await _context.OrderDetails
            .Include(od => od.Order)
            .Include(od => od.Product)
            .ToListAsync();
    }

    // Get order details by ID
    public async Task<OrderDetails?> GetByIdAsync(int id)
    {
        return await _context.OrderDetails
            .Include(od => od.Order)
            .Include(od => od.Product)
            .FirstOrDefaultAsync(od => od.OrderDetailsId == id);
    }

    // Add order details
    public async Task AddAsync(OrderDetails orderDetails)
    {
        await _context.OrderDetails.AddAsync(orderDetails);
        await _context.SaveChangesAsync();
    }

    // Update order details
    public async Task UpdateAsync(OrderDetails orderDetails)
    {
        _context.OrderDetails.Update(orderDetails);
        await _context.SaveChangesAsync();
    }

    // Delete order details
    public async Task DeleteAsync(int id)
    {
        var orderDetails = await _context.OrderDetails
            .FindAsync(id);

        if (orderDetails != null)
        {
            _context.OrderDetails.Remove(orderDetails);
            await _context.SaveChangesAsync();
        }
    }
}