using PO.Application.Common;
using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public Task<PagedResult<Product>> GetProductsAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending) =>
        _repository.GetPagedAsync(pageNumber, pageSize, sortBy, sortDescending);

    public Task<Product?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
    public Task AddAsync(Product product) => _repository.AddAsync(product);
    public Task UpdateAsync(Product product) => _repository.UpdateAsync(product);
    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
}
