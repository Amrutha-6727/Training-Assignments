using Microsoft.Extensions.DependencyInjection;
using PO.Application.Contracts;
using PO.Entities;

namespace PO.Repository;

public static class RepositoryExtension
{
    public static IServiceCollection AddRepositoryRegistration(this IServiceCollection collection)
    {
        collection.AddScoped<ICommonRepository<Customer>, CommonRepository<Customer>>();
        collection.AddScoped<ICommonRepository<Order>, CommonRepository<Order>>();
        collection.AddScoped<ICommonRepository<Invoice>, CommonRepository<Invoice>>();
        collection.AddScoped<ICommonRepository<Category>, CommonRepository<Category>>();
        return collection;
    }

}
