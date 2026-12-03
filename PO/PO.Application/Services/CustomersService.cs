
using PO.Application.Common;
using PO.Application.Interfaces;
using PO.Models;

namespace PO.Application.Services;

public class CustomersService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomersService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public Task<PagedResult<Customer>> GetCustomersAsync(int pageNumber, int pageSize, string? sortBy, bool sortDescending) =>
        _customerRepository.GetPagedAsync(pageNumber, pageSize, sortBy, sortDescending);

    public async Task<Customer?> GetCustomerById(int id)
    {
        return await _customerRepository.GetCustomerById(id);
    }

    public async Task AddCustomer(Customer customer)
    {
        await _customerRepository.AddCustomer(customer);
    }

    public async Task UpdateCustomer(Customer customer)
    {
        await _customerRepository.UpdateCustomer(customer);
    }

    public async Task DeleteCustomer(int id)
    {
        await _customerRepository.DeleteCustomer(id);
    }
}
