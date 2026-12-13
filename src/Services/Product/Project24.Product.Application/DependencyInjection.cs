using Microsoft.Extensions.DependencyInjection;
using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.DTOs;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Features.Products.Commands.CreateProduct;
using Project24.Product.Application.Features.Products.Commands.UpdateProduct;
using Project24.Product.Application.Features.Products.Commands.DeleteProduct;
using Project24.Product.Application.Features.Products.Queries.GetProduct;
using Project24.Product.Application.Features.Products.Queries.GetProducts;
using Project24.Product.Application.Features.Products.Queries.SearchProducts;
namespace Project24.Product.Application;
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICommandHandler<CreateProductCommand, Guid>, CreateProductCommandHandler>();
        services.AddScoped<ICommandHandler<UpdateProductCommand, bool>, UpdateProductCommandHandler>();
        services.AddScoped<ICommandHandler<DeleteProductCommand, bool>, DeleteProductCommandHandler>();
        services.AddScoped<IQueryHandler<GetProductQuery, ProductDto?>, GetProductQueryHandler>();
        services.AddScoped<IQueryHandler<GetProductsQuery, PagedResult<ProductDto>>, GetProductsQueryHandler>();
        services.AddScoped<IQueryHandler<SearchProductsQuery, PagedResult<ProductDto>>, SearchProductsQueryHandler>();
        return services;
    }
}
