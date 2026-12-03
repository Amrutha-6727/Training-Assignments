using Microsoft.EntityFrameworkCore;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class ShipperRepository : IShipperRepository
{
    private readonly AppDbContext _context;

    public ShipperRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<List<Shipper>> GetAllAsync() => _context.Shippers
        .AsNoTracking()
        .ToListAsync();

    public Task<Shipper?> GetByIdAsync(int id) => _context.Shippers
        .AsNoTracking()
        .FirstOrDefaultAsync(shipper => shipper.ShipperId == id);

    public async Task AddAsync(Shipper shipper)
    {
        await _context.Shippers.AddAsync(shipper);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Shipper shipper)
    {
        _context.Shippers.Update(shipper);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var shipper = await _context.Shippers.FindAsync(id);
        if (shipper is null)
        {
            return;
        }

        _context.Shippers.Remove(shipper);
        await _context.SaveChangesAsync();
    }
}
