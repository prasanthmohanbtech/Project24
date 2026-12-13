using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;
using Project24.Review.Application;
using Project24.Review.Domain;
namespace Project24.Review.Infrastructure;
public sealed class ReviewDb(DbContextOptions<ReviewDb> options) : DbContext(options)
{
    public DbSet<ProductReview> Reviews => Set<ProductReview>();
    protected override void OnModelCreating(ModelBuilder model)
    {
        var e = model.Entity<ProductReview>(); e.HasKey(x => x.Id);
        e.HasIndex(x => new { x.ProductId, x.CustomerId }).IsUnique();
        e.Property(x => x.Comment).HasMaxLength(2000).IsRequired();
        e.ToTable("Reviews", t => t.HasCheckConstraint("CK_Review_Rating", "Rating BETWEEN 1 AND 5"));
    }
}
public sealed class ReviewRepository(ReviewDb db) : IReviewRepository
{
    public async Task AddAsync(ProductReview review, CancellationToken ct) => await db.Reviews.AddAsync(review, ct);
    public Task<ProductReview?> FindAsync(Guid id, Guid customerId, CancellationToken ct) => db.Reviews.SingleOrDefaultAsync(x => x.Id == id && x.CustomerId == customerId, ct);
    public async Task<IReadOnlyList<ProductReview>> ListAsync(Guid productId, int page, CancellationToken ct) => await db.Reviews.AsNoTracking().Where(x => x.ProductId == productId).OrderByDescending(x => x.CreatedAtUtc).ThenBy(x => x.Id).Skip((page-1)*20).Take(20).ToListAsync(ct);
    public async Task<RatingSummary> SummaryAsync(Guid productId, CancellationToken ct) => await db.Reviews.Where(x => x.ProductId == productId).GroupBy(x => x.ProductId).Select(g => new RatingSummary(g.Count(), g.Average(x => x.Rating))).SingleOrDefaultAsync(ct) ?? new RatingSummary(0,0);
    public void Remove(ProductReview review) => db.Reviews.Remove(review);
    public async Task SaveAsync(CancellationToken ct)
    {
        try { await db.SaveChangesAsync(ct); }
        catch (DbUpdateException ex) when (ex.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 }) { throw new DuplicateReviewException(); }
    }
}
