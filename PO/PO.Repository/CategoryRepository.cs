using Microsoft.EntityFrameworkCore;
using PO.Application.Common;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Category>> GetPagedAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending)
    {
        ValidatePaging(pageNumber, pageSize);
        var query = _context.Categories.AsNoTracking();
        var sortField = string.IsNullOrWhiteSpace(sortBy)
            ? "categoryid"
            : sortBy.Trim().ToLowerInvariant();
        var orderedQuery = sortField switch
        {
            "id" or "categoryid" => sortDescending ? query.OrderByDescending(c => c.CategoryId) : query.OrderBy(c => c.CategoryId),
            "categoryname" or "name" => sortDescending ? query.OrderByDescending(c => c.CategoryName) : query.OrderBy(c => c.CategoryName),
            "description" => sortDescending ? query.OrderByDescending(c => c.Description) : query.OrderBy(c => c.Description),
            _ => throw new ArgumentException("Unsupported category sort field.", nameof(sortBy))
        };
        var totalCount = await query.CountAsync();
        var items = await orderedQuery.ThenBy(c => c.CategoryId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Category> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }

    public Task<Category?> GetByIdAsync(int id) => _context.Categories.FindAsync(id).AsTask();

    public async Task AddAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Category category)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null)
        {
            return;
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
    }

    private static void ValidatePaging(int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be at least 1.");
        }

        if (pageSize < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be at least 1.");
        }
    }
}
