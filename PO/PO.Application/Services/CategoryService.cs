using PO.Application.Common;
using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public Task<PagedResult<Category>> GetCategoriesAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending) =>
        _repository.GetPagedAsync(pageNumber, pageSize, sortBy, sortDescending);

    public Task<Category?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);
    public Task AddAsync(Category category) => _repository.AddAsync(category);
    public Task UpdateAsync(Category category) => _repository.UpdateAsync(category);
    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
}
