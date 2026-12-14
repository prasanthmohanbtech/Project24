using Microsoft.EntityFrameworkCore;
using Project24.Cart.Application;
using CartEntity=Project24.Cart.Domain.Cart;
namespace Project24.Cart.Infrastructure;
public sealed class CartDb(DbContextOptions<CartDb> options):DbContext(options)
{
    public DbSet<CartEntity> Carts=>Set<CartEntity>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        var cart=model.Entity<CartEntity>(); cart.HasKey(x=>x.Id); cart.HasIndex(x=>x.CustomerId).IsUnique(); cart.Property(x=>x.Version).IsConcurrencyToken();
        cart.OwnsMany(x=>x.Lines,line=> { line.ToTable("CartLines"); line.WithOwner().HasForeignKey("CartId"); line.HasKey("CartId",nameof(Project24.Cart.Domain.CartLine.ProductId)); line.Property(x=>x.UnitPrice).HasPrecision(18,2); });
    }
}
public sealed class CartRepository(CartDb db):ICartRepository
{
    public Task<CartEntity?> Find(Guid customerId,CancellationToken ct)=>db.Carts.Include(x=>x.Lines).SingleOrDefaultAsync(x=>x.CustomerId==customerId,ct);
    public void Add(CartEntity cart)=>db.Carts.Add(cart);
    public async Task Save(CancellationToken ct)=>await db.SaveChangesAsync(ct);
}
