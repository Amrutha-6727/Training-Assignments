using PO.Application.Common;
using PO.Models;

namespace PO.Application.Interfaces;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending);
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
}
