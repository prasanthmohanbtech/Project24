using Microsoft.EntityFrameworkCore;
using Project24.Inventory.Domain.Entities;
namespace Project24.Inventory.Infrastructure.Persistence;
public sealed class InventoryDbContext(DbContextOptions<InventoryDbContext> options) : DbContext(options)
{
    public DbSet<InventoryItem> Items => Set<InventoryItem>();
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        var i=b.Entity<InventoryItem>();
        i.HasKey(x=>x.Id); i.HasIndex(x=>new {x.ProductId,x.WarehouseId}).IsUnique();
        i.Ignore(x=>x.AvailableQuantity); i.Ignore(x=>x.DomainEvents);
        i.Property<Guid>("Version").IsConcurrencyToken();
        i.HasOne<Warehouse>().WithMany().HasForeignKey(x=>x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        i.HasMany(x=>x.Reservations).WithOne().HasForeignKey("InventoryItemId");
        i.Navigation(x=>x.Reservations).HasField("_reservations").UsePropertyAccessMode(PropertyAccessMode.Field);
        var r=b.Entity<StockReservation>(); r.HasKey(x=>x.Id);
        r.HasIndex("InventoryItemId",nameof(StockReservation.OrderId)).IsUnique();
        var w=b.Entity<Warehouse>(); w.HasKey(x=>x.Id); w.HasIndex(x=>x.Code).IsUnique();
    }
}
