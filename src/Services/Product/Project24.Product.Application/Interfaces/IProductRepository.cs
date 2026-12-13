
using ProductEntity = Project24.Product.Domain.Entities.Product;

namespace Project24.Product.Application.Interfaces;

public interface IProductRepository
{
    Task<ProductEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ProductEntity?> GetBySkuAsync(
        string sku,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySkuAsync(
        string sku,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductEntity>> GetAllAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductEntity>> SearchAsync(
        string keyword,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        string? keyword = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        ProductEntity product,
        CancellationToken cancellationToken = default);

    void Update(ProductEntity product);

    void Remove(ProductEntity product);
}
