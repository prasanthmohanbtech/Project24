namespace Project24.Review.Domain;
public sealed class ProductReview
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid CustomerId { get; private set; }
    public int Rating { get; private set; }
    public string Comment { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    private ProductReview() { }
    public ProductReview(Guid productId, Guid customerId, int rating, string comment)
    {
        if (productId == Guid.Empty || customerId == Guid.Empty) throw new ArgumentException("Valid IDs required.");
        Id = Guid.NewGuid(); ProductId = productId; CustomerId = customerId; CreatedAtUtc = DateTime.UtcNow;
        Edit(rating, comment);
    }
    public void Edit(int rating, string comment)
    {
        if (rating is < 1 or > 5 || comment is null || comment.Length > 2000) throw new ArgumentException("Rating must be 1–5 and comment at most 2000 characters.");
        Rating = rating; Comment = comment.Trim();
    }
}
