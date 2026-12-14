using Microsoft.EntityFrameworkCore;
using Project24.Product.Application.Interfaces;
using Project24.Product.Infrastructure.Persistence;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Infrastructure.Repositories;
public sealed class ProductRepository(ProductDbContext db) : IProductRepository
{
    public Task<ProductEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) => db.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    public Task<ProductEntity?> GetBySkuAsync(string sku, CancellationToken cancellationToken = default) => db.Products.FirstOrDefaultAsync(p => p.Sku == sku.Trim().ToUpperInvariant(), cancellationToken);
    public Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken = default) => db.Products.AnyAsync(p => p.Sku == sku.Trim().ToUpperInvariant(), cancellationToken);
    public async Task<IReadOnlyList<ProductEntity>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default) => await Page(db.Products.AsNoTracking(), pageNumber, pageSize).ToListAsync(cancellationToken);
    public async Task<IReadOnlyList<ProductEntity>> SearchAsync(string keyword, int pageNumber, int pageSize, CancellationToken cancellationToken = default) => await Page(Filter(db.Products.AsNoTracking(), keyword), pageNumber, pageSize).ToListAsync(cancellationToken);
    public Task<int> CountAsync(string? keyword = null, CancellationToken cancellationToken = default) => (string.IsNullOrWhiteSpace(keyword) ? db.Products.AsNoTracking() : Filter(db.Products.AsNoTracking(), keyword)).CountAsync(cancellationToken);
    public async Task AddAsync(ProductEntity product, CancellationToken cancellationToken = default) { await db.Products.AddAsync(product, cancellationToken); }
    public void Update(ProductEntity product) { if (db.Entry(product).State == EntityState.Detached) db.Products.Update(product); }
    public void Remove(ProductEntity product) => db.Products.Remove(product);
    private static IQueryable<ProductEntity> Page(IQueryable<ProductEntity> query, int page, int size) => query.OrderBy(p => p.Name).ThenBy(p => p.Id).Skip((page - 1) * size).Take(size);
    private static IQueryable<ProductEntity> Filter(IQueryable<ProductEntity> query, string keyword)
    {
        string k = keyword.Trim().ToLowerInvariant();
        return query.Where(p => p.Name.ToLower().Contains(k) || p.Description.ToLower().Contains(k) || p.Sku.ToLower().Contains(k));
    }
}
