namespace Project24.Inventory.Domain.Events;
public sealed record StockReservedDomainEvent(Guid InventoryItemId, Guid ProductId, Guid WarehouseId, Guid ReservationId, Guid OrderId, int Quantity) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; } = DateTime.UtcNow;
}
