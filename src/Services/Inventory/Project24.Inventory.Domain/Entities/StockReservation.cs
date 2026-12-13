using Project24.Inventory.Domain.Enums;
namespace Project24.Inventory.Domain.Entities;
public sealed class StockReservation
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public int Quantity { get; private set; }
    public ReservationStatus Status { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    private StockReservation() { }
    internal StockReservation(Guid orderId, int quantity)
    {
        Id = Guid.NewGuid(); OrderId = orderId; Quantity = quantity;
        Status = ReservationStatus.Reserved; CreatedAtUtc = DateTime.UtcNow;
    }
    internal void Release() => Status = ReservationStatus.Released;
    internal void Confirm() => Status = ReservationStatus.Confirmed;
}
