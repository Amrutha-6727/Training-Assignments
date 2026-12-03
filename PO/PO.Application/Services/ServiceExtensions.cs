
using PO.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace PO.Application;

public static class ServiceExtensions
{
    public static IServiceCollection AddServiceRegistrations(this IServiceCollection collection) { 
        collection.AddScoped<CustomerService>();
        return collection;
    }
}
