using Microsoft.EntityFrameworkCore;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly AppDbContext _context;

    public SupplierRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Supplier>> GetAllAsync() => _context.Suppliers
        .AsNoTracking()
        .ToListAsync();

    public Task<Supplier?> GetByIdAsync(int id) => _context.Suppliers
        .AsNoTracking()
        .FirstOrDefaultAsync(supplier => supplier.SupplierId == id);

    public async Task AddAsync(Supplier supplier)
    {
        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Supplier supplier)
    {
        _context.Suppliers.Update(supplier);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            return;
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();
    }
}
