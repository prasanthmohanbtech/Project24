using Microsoft.EntityFrameworkCore;
using Project24.Notification.Application;
using Item = Project24.Notification.Domain.Notification;
namespace Project24.Notification.Infrastructure;
public sealed class NotificationDb(DbContextOptions<NotificationDb> options) : DbContext(options)
{
    public DbSet<Item> Notifications => Set<Item>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Item>().HasKey(x => x.Id);
        model.Entity<Item>().HasIndex(x => new { x.CustomerId, x.CreatedAtUtc });
        model.Entity<Item>().Property(x => x.Message).HasMaxLength(1000).IsRequired();
    }
}
public sealed class NotificationRepository(NotificationDb db) : INotificationRepository
{
    public async Task AddAsync(Item item, CancellationToken ct) => await db.Notifications.AddAsync(item, ct);
    public async Task<IReadOnlyList<Item>> ListAsync(Guid customerId, CancellationToken ct) => await db.Notifications.AsNoTracking().Where(x => x.CustomerId == customerId).OrderByDescending(x => x.CreatedAtUtc).ThenBy(x => x.Id).Take(100).ToListAsync(ct);
    public Task<Item?> FindAsync(Guid customerId, Guid id, CancellationToken ct) => db.Notifications.SingleOrDefaultAsync(x => x.CustomerId == customerId && x.Id == id, ct);
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
