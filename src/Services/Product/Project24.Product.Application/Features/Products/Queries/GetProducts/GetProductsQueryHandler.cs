using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Application.Common.Mappings;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Common.Validation;
using Project24.Product.Application.DTOs;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Application.Features.Products.Queries.GetProducts;
public sealed class GetProductsQueryHandler(IProductRepository repository) : IQueryHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> HandleAsync(GetProductsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        PaginationValidator.Validate(request.PageNumber, request.PageSize);
        int count = await repository.CountAsync(cancellationToken: cancellationToken);
        var products = await repository.GetAllAsync(request.PageNumber, request.PageSize, cancellationToken);
        return new PagedResult<ProductDto>(products.ToDtos(), request.PageNumber, request.PageSize, count);
    }
}
