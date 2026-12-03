using PO.Application.Common;
using PO.Models;

namespace PO.Application.Interfaces;

public interface ICategoryRepository
{
    Task<PagedResult<Category>> GetPagedAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending);
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(int id);
}
