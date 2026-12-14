
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Project24.Product.Infrastructure.Persistence;

public sealed class ProductDbContextFactory
    : IDesignTimeDbContextFactory<ProductDbContext>
{
    public ProductDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder =
            new DbContextOptionsBuilder<ProductDbContext>();

        string databasePath = Path.GetFullPath(
            Path.Combine(
                Directory.GetCurrentDirectory(),
                "project24-product.db"));

        optionsBuilder.UseSqlite(
            $"Data Source={databasePath}");

        return new ProductDbContext(
            optionsBuilder.Options);
    }
}
