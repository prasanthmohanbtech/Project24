using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Project24.Payment.Application;
using PaymentEntity = Project24.Payment.Domain.Payment;
namespace Project24.Payment.Infrastructure;
public sealed class PaymentDb(DbContextOptions<PaymentDb> options) : DbContext(options)
{
    public DbSet<PaymentEntity> Payments => Set<PaymentEntity>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        var b = model.Entity<PaymentEntity>(); b.HasKey(p=>p.Id);
        b.HasIndex(p=>p.OrderId).IsUnique(); b.Property(p=>p.Version).IsConcurrencyToken();
    }
}
public sealed class PaymentRepository(PaymentDb db) : IPaymentRepository
{
    public Task<PaymentEntity?> FindAsync(Guid orderId,CancellationToken ct) => db.Payments.SingleOrDefaultAsync(p=>p.OrderId==orderId,ct);
    public async Task<bool> InsertAsync(PaymentEntity payment,CancellationToken ct)
    {
        db.Payments.Add(payment);
        try { await db.SaveChangesAsync(ct); return true; }
        catch(DbUpdateException e) when(e.InnerException is SqliteException { SqliteExtendedErrorCode:2067 })
        { db.Entry(payment).State=EntityState.Detached; return false; }
    }
    public async Task SaveAsync(CancellationToken ct) => await db.SaveChangesAsync(ct);
}
