
using Project24.Product.Application.DTOs;
using ProductEntity = Project24.Product.Domain.Entities.Product;

namespace Project24.Product.Application.Common.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(
        this ProductEntity product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Sku,
            product.Price.Amount,
            product.Price.Currency,
            product.IsActive,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }

    public static IReadOnlyList<ProductDto> ToDtos(
        this IEnumerable<ProductEntity> products)
    {
        ArgumentNullException.ThrowIfNull(products);

        return products
            .Select(product => product.ToDto())
            .ToList();
    }
}
