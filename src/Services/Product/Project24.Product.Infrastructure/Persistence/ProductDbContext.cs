
using Microsoft.EntityFrameworkCore;
using ProductEntity = Project24.Product.Domain.Entities.Product;

namespace Project24.Product.Infrastructure.Persistence;

public sealed class ProductDbContext : DbContext
{
    public ProductDbContext(
        DbContextOptions<ProductDbContext> options)
        : base(options)
    {
    }

    public DbSet<ProductEntity> Products =>
        Set<ProductEntity>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ProductDbContext).Assembly);
    }
}
