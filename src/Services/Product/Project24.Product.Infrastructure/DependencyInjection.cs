using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Interfaces;
using Project24.Product.Infrastructure.Messaging;
using Project24.Product.Infrastructure.Persistence;
using Project24.Product.Infrastructure.Repositories;
namespace Project24.Product.Infrastructure;
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        services.AddDbContext<ProductDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDispatcher, Dispatcher>();
        return services;
    }
}
