using PO.Application.Common;
using PO.Models;

namespace PO.Application.Interfaces;

public interface ICustomerRepository
{
    Task<PagedResult<Customer>> GetPagedAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending);
    Task<Customer?> GetCustomerById(int id);
    Task AddCustomer(Customer customer);
    Task UpdateCustomer(Customer customer);
    Task DeleteCustomer(int id);
}