using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class ShipperService
{
    private readonly IShipperRepository _repository;

    public ShipperService(IShipperRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Shipper>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Shipper?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
    public Task AddAsync(Shipper shipper) => _repository.AddAsync(shipper);
    public Task UpdateAsync(Shipper shipper) => _repository.UpdateAsync(shipper);
    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
}
