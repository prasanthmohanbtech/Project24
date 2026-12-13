namespace Project24.Inventory.Domain.Events;
public sealed record StockAddedDomainEvent(Guid InventoryItemId, Guid ProductId, Guid WarehouseId, int Quantity) : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAtUtc { get; } = DateTime.UtcNow;
}
