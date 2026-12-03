using Microsoft.EntityFrameworkCore;
using PO.Application.Common;
using PO.Application.Interfaces;
using PO.Dal;
using PO.Models;

namespace PO.Repository.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _context;

    public CustomerRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Customer>> GetPagedAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending)
    {
        ValidatePaging(pageNumber, pageSize);
        var query = _context.Customers.AsNoTracking();
        var sortField = string.IsNullOrWhiteSpace(sortBy)
            ? "customerid"
            : sortBy.Trim().ToLowerInvariant();
        var orderedQuery = sortField switch
        {
            "id" or "customerid" => sortDescending ? query.OrderByDescending(c => c.CustomerId) : query.OrderBy(c => c.CustomerId),
            "firstname" => sortDescending ? query.OrderByDescending(c => c.FirstName) : query.OrderBy(c => c.FirstName),
            "lastname" => sortDescending ? query.OrderByDescending(c => c.LastName) : query.OrderBy(c => c.LastName),
            "email" => sortDescending ? query.OrderByDescending(c => c.Email) : query.OrderBy(c => c.Email),
            "phonenumber" or "phone" => sortDescending ? query.OrderByDescending(c => c.PhoneNumber) : query.OrderBy(c => c.PhoneNumber),
            _ => throw new ArgumentException("Unsupported customer sort field.", nameof(sortBy))
        };
        var totalCount = await query.CountAsync();
        var items = await orderedQuery.ThenBy(c => c.CustomerId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Customer> { Items = items, TotalCount = totalCount, PageNumber = pageNumber, PageSize = pageSize };
    }

    public Task<Customer?> GetCustomerById(int id) => _context.Customers.FindAsync(id).AsTask();

    public async Task AddCustomer(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCustomer(Customer customer)
    {
        _context.Customers.Update(customer);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer is null)
        {
            return;
        }

        _context.Customers.Remove(customer);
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