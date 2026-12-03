using PO.Models;

namespace PO.Application.Interfaces;

public interface IShipperRepository
{
    Task<List<Shipper>> GetAllAsync();
    Task<Shipper?> GetByIdAsync(int id);
    Task AddAsync(Shipper shipper);
    Task UpdateAsync(Shipper shipper);
    Task DeleteAsync(int id);
}
