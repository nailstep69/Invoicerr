using Microsoft.Extensions.DependencyInjection;
using DataAccess.Repositories;
using DataAccess.Repositories.Interfaces;

namespace DataAccess.Extensions;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();

        return services;
    }
}