using Microsoft.EntityFrameworkCore;
using Project24.Order.Application;
using Entity=Project24.Order.Domain.Order;
namespace Project24.Order.Infrastructure;
public sealed class OrderDb(DbContextOptions<OrderDb> options):DbContext(options)
{
 public DbSet<Entity> Orders=>Set<Entity>();
 protected override void OnModelCreating(ModelBuilder model) { var order=model.Entity<Entity>();order.HasKey(x=>x.Id);order.HasIndex(x=>x.CustomerId);order.Property(x=>x.Version).IsConcurrencyToken();order.OwnsMany(x=>x.Lines,l=>{l.ToTable("OrderLines");l.WithOwner().HasForeignKey("OrderId");l.HasKey("OrderId",nameof(Project24.Order.Domain.OrderLine.ProductId));l.Property(x=>x.UnitPrice).HasPrecision(18,2);}); }
}
public sealed class OrderRepository(OrderDb db):IOrderRepository
{
 public Task<Entity?> Find(Guid id,CancellationToken ct)=>db.Orders.Include(x=>x.Lines).SingleOrDefaultAsync(x=>x.Id==id,ct);
 public Task<List<Entity>> List(Guid customerId,int page,CancellationToken ct)=>db.Orders.AsNoTracking().Include(x=>x.Lines).Where(x=>x.CustomerId==customerId).OrderByDescending(x=>x.CreatedAtUtc).ThenBy(x=>x.Id).Skip((page-1)*20).Take(20).ToListAsync(ct);
 public void Add(Entity order)=>db.Orders.Add(order);
 public async Task Save(CancellationToken ct)=>await db.SaveChangesAsync(ct);
}
