using Project24.Review.Domain;
namespace Project24.Review.Application;
public sealed class DuplicateReviewException : Exception { }
public sealed record RatingSummary(int Count, double Average);
public interface IReviewRepository
{
    Task AddAsync(ProductReview review, CancellationToken ct);
    Task<ProductReview?> FindAsync(Guid id, Guid customerId, CancellationToken ct);
    Task<IReadOnlyList<ProductReview>> ListAsync(Guid productId, int page, CancellationToken ct);
    Task<RatingSummary> SummaryAsync(Guid productId, CancellationToken ct);
    void Remove(ProductReview review);
    Task SaveAsync(CancellationToken ct);
}
public sealed class ReviewService(IReviewRepository repository)
{
    public async Task<ProductReview> CreateAsync(Guid productId, Guid customerId, int rating, string comment, CancellationToken ct)
    {
        var review = new ProductReview(productId, customerId, rating, comment);
        await repository.AddAsync(review, ct); await repository.SaveAsync(ct); return review;
    }
    public Task<IReadOnlyList<ProductReview>> ListAsync(Guid productId, int page, CancellationToken ct) => repository.ListAsync(productId, page, ct);
    public Task<RatingSummary> SummaryAsync(Guid productId, CancellationToken ct) => repository.SummaryAsync(productId, ct);
    public async Task<bool> EditAsync(Guid id, Guid customerId, int rating, string comment, CancellationToken ct)
    {
        var review = await repository.FindAsync(id, customerId, ct); if (review is null) return false;
        review.Edit(rating, comment); await repository.SaveAsync(ct); return true;
    }
    public async Task<bool> DeleteAsync(Guid id, Guid customerId, CancellationToken ct)
    {
        var review = await repository.FindAsync(id, customerId, ct); if (review is null) return false;
        repository.Remove(review); await repository.SaveAsync(ct); return true;
    }
}
