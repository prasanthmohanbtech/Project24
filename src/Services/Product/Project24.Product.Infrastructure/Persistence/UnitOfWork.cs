using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Project24.Product.Application.Interfaces;
using Project24.Product.Application.Common.Exceptions;
using ProductEntity = Project24.Product.Domain.Entities.Product;
namespace Project24.Product.Infrastructure.Persistence;
public sealed class UnitOfWork(ProductDbContext db) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try { return await db.SaveChangesAsync(cancellationToken); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteErrorCode: 19, SqliteExtendedErrorCode: 2067 } sqlite && sqlite.Message.Contains("Products.Sku", StringComparison.OrdinalIgnoreCase))
        {
            var product = ex.Entries.Select(e => e.Entity).OfType<ProductEntity>().FirstOrDefault();
            if (product is null) throw;
            throw new DuplicateSkuException(product.Sku);
        }
    }
}
