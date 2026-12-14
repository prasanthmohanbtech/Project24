namespace Project24.Payment.Domain;
public enum PaymentStatus { Succeeded, Failed, Refunded }
public sealed class Payment
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public long AmountPaise { get; private set; }
    public PaymentStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public Guid Version { get; private set; }
    private Payment() { }
    public Payment(Guid orderId, long amountPaise, bool succeed)
    {
        if (orderId == Guid.Empty || amountPaise <= 0) throw new ArgumentException("Valid order and positive amount required.");
        Id = Guid.NewGuid(); OrderId = orderId; AmountPaise = amountPaise;
        Status = succeed ? PaymentStatus.Succeeded : PaymentStatus.Failed;
        CreatedAtUtc = DateTime.UtcNow; Version = Guid.NewGuid();
    }
    public void Refund()
    {
        if (Status == PaymentStatus.Refunded) return;
        if (Status != PaymentStatus.Succeeded) throw new InvalidOperationException("Only successful payments can be refunded.");
        Status = PaymentStatus.Refunded; Version = Guid.NewGuid();
    }
}
