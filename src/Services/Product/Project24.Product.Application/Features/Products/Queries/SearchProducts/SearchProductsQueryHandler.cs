using Project24.Product.Application.Abstractions.Messaging;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using Project24.Product.Application.Common.Mappings;
using Project24.Product.Application.Common.Models;
using Project24.Product.Application.Common.Validation;
using Project24.Product.Application.DTOs;
using Project24.Product.Domain.ValueObjects;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Application.Features.Products.Queries.SearchProducts;
public sealed class SearchProductsQueryHandler(IProductRepository repository) : IQueryHandler<SearchProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> HandleAsync(SearchProductsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        PaginationValidator.Validate(request.PageNumber, request.PageSize);
        if (string.IsNullOrWhiteSpace(request.Keyword)) throw new RequestValidationException("Search keyword is required.");
        string keyword = request.Keyword.Trim();
        if (keyword.Length > 200) throw new RequestValidationException("Search keyword cannot exceed 200 characters.");
        int count = await repository.CountAsync(keyword, cancellationToken);
        var products = await repository.SearchAsync(keyword, request.PageNumber, request.PageSize, cancellationToken);
        return new PagedResult<ProductDto>(products.ToDtos(), request.PageNumber, request.PageSize, count);
    }
}
