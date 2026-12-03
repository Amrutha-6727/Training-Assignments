using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class SupplierService
{
    private readonly ISupplierRepository _repository;

    public SupplierService(ISupplierRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Supplier>> GetAllAsync() => _repository.GetAllAsync();
    public Task<Supplier?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
    public Task AddAsync(Supplier supplier) => _repository.AddAsync(supplier);
    public Task UpdateAsync(Supplier supplier) => _repository.UpdateAsync(supplier);
    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
}
