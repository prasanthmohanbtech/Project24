namespace Project24.Notification.Domain;
public sealed class Notification
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
    public bool IsRead { get; private set; }
    private Notification() { }
    public Notification(Guid customerId, string message)
    {
        if (customerId == Guid.Empty || string.IsNullOrWhiteSpace(message) || message.Length > 1000)
            throw new ArgumentException("Valid customer and message of 1–1000 characters required.");
        Id = Guid.NewGuid(); CustomerId = customerId; Message = message.Trim(); CreatedAtUtc = DateTime.UtcNow;
    }
    public void MarkRead() => IsRead = true;
}
