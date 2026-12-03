using Microsoft.EntityFrameworkCore;
using PO.Application.Common;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Product>> GetPagedAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending)
    {
        ValidatePaging(pageNumber, pageSize);
        var query = _context.Products
            .AsNoTracking()
            .Include(product => product.Category)
            .Include(product => product.Supplier);
        var sortField = string.IsNullOrWhiteSpace(sortBy)
            ? "productid"
            : sortBy.Trim().ToLowerInvariant();
        var orderedQuery = sortField switch
        {
            "id" or "productid" => sortDescending ? query.OrderByDescending(p => p.ProductId) : query.OrderBy(p => p.ProductId),
            "productname" or "name" => sortDescending ? query.OrderByDescending(p => p.ProductName) : query.OrderBy(p => p.ProductName),
            "unitprice" or "price" => sortDescending ? query.OrderByDescending(p => p.UnitPrice) : query.OrderBy(p => p.UnitPrice),
            "description" => sortDescending ? query.OrderByDescending(p => p.Description) : query.OrderBy(p => p.Description),
            "madein" => sortDescending ? query.OrderByDescending(p => p.MadeIn) : query.OrderBy(p => p.MadeIn),
            "gender" => sortDescending ? query.OrderByDescending(p => p.Gender) : query.OrderBy(p => p.Gender),
            "categoryid" => sortDescending ? query.OrderByDescending(p => p.CategoryId) : query.OrderBy(p => p.CategoryId),
            "categoryname" => sortDescending ? query.OrderByDescending(p => p.Category.CategoryName) : query.OrderBy(p => p.Category.CategoryName),
            "supplierid" => sortDescending ? query.OrderByDescending(p => p.SupplierId) : query.OrderBy(p => p.SupplierId),
            "suppliername" or "companyname" => sortDescending ? query.OrderByDescending(p => p.Supplier.CompanyName) : query.OrderBy(p => p.Supplier.CompanyName),
            _ => throw new ArgumentException("Unsupported product sort field.", nameof(sortBy))
        };
        var totalCount = await query.CountAsync();
        var items = await orderedQuery.ThenBy(p => p.ProductId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Product> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }

    public Task<Product?> GetByIdAsync(int id) => _context.Products.FindAsync(id).AsTask();

    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
        {
            return;
        }

        _context.Products.Remove(product);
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
