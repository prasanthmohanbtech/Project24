using PaymentEntity = Project24.Payment.Domain.Payment;
using Project24.Payment.Domain;
namespace Project24.Payment.Application;
public interface IPaymentRepository
{
    Task<PaymentEntity?> FindAsync(Guid orderId, CancellationToken ct);
    Task<bool> InsertAsync(PaymentEntity payment, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
public sealed record PaymentDto(Guid Id, Guid OrderId, long AmountPaise, string Currency, string Status, DateTime CreatedAtUtc);
public sealed class PaymentService(IPaymentRepository repository)
{
    private static PaymentDto Map(PaymentEntity p) => new(p.Id,p.OrderId,p.AmountPaise,"INR",p.Status.ToString(),p.CreatedAtUtc);
    public async Task<PaymentDto?> GetAsync(Guid orderId,CancellationToken ct) => await repository.FindAsync(orderId,ct) is { } p ? Map(p) : null;
    public async Task<PaymentDto> PayAsync(Guid orderId,long amountPaise,bool succeed,CancellationToken ct)
    {
        var candidate = new PaymentEntity(orderId,amountPaise,succeed);
        var p = await repository.FindAsync(orderId,ct);
        if (p is null)
        {
            if (await repository.InsertAsync(candidate,ct)) return Map(candidate);
            p = await repository.FindAsync(orderId,ct) ?? throw new InvalidOperationException("Concurrent payment; retry.");
        }
        if (p.AmountPaise != amountPaise) throw new InvalidOperationException("Conflicting payment amount.");
        return Map(p);
    }
    public async Task<PaymentDto?> RefundAsync(Guid orderId,CancellationToken ct)
    {
        var p = await repository.FindAsync(orderId,ct);
        if (p is null) return null;
        p.Refund(); await repository.SaveAsync(ct); return Map(p);
    }
}
