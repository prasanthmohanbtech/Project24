using Project24.Inventory.Domain.Enums;
using Project24.Inventory.Domain.Events;
using Project24.Inventory.Domain.ValueObjects;
using Project24.Inventory.Domain.Exceptions;
namespace Project24.Inventory.Domain.Entities;
public sealed class InventoryItem
{
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private readonly List<StockReservation> _reservations = new();
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public int OnHandQuantity { get; private set; }
    public int ReservedQuantity { get; private set; }
    public int AvailableQuantity => OnHandQuantity - ReservedQuantity;
    public IReadOnlyCollection<StockReservation> Reservations => _reservations.AsReadOnly();
    private InventoryItem() { }
    public InventoryItem(Guid productId, Guid warehouseId)
    {
        if (productId == Guid.Empty || warehouseId == Guid.Empty)
            throw new InventoryException("Product and warehouse IDs are required.");
        Id = Guid.NewGuid(); ProductId = productId; WarehouseId = warehouseId;
    }
    public void AddStock(int quantity)
    {
        ValidateQuantity(quantity);
        if (quantity > int.MaxValue - OnHandQuantity) throw new InventoryException("Stock limit exceeded.");
        OnHandQuantity += quantity;
        _domainEvents.Add(new StockAddedDomainEvent(Id, ProductId, WarehouseId, quantity));
    }
    public Guid ReserveStock(Guid orderId, int quantity)
    {
        ValidateQuantity(quantity);
        if (orderId == Guid.Empty) throw new InventoryException("Order ID is required.");
        var existing = _reservations.SingleOrDefault(x => x.OrderId == orderId);
        if (existing is not null)
        {
            if (existing.Quantity != quantity || existing.Status == ReservationStatus.Released)
                throw new InventoryException("Conflicting reservation request.");
            return existing.Id;
        }
        if (quantity > AvailableQuantity) throw new InventoryException("Insufficient available stock.");
        var reservation = new StockReservation(orderId, quantity);
        _reservations.Add(reservation); ReservedQuantity += quantity;
        _domainEvents.Add(new StockReservedDomainEvent(Id, ProductId, WarehouseId, reservation.Id, orderId, quantity));
        return reservation.Id;
    }
    public void ReleaseStock(Guid reservationId)
    {
        var reservation = FindReservation(reservationId);
        if (reservation.Status == ReservationStatus.Released) return;
        if (reservation.Status != ReservationStatus.Reserved) throw new InventoryException("Cannot release confirmed stock.");
        ReservedQuantity -= reservation.Quantity; reservation.Release();
        _domainEvents.Add(new StockReleasedDomainEvent(Id, ProductId, WarehouseId, reservation.Id, reservation.OrderId, reservation.Quantity));
    }
    public void ConfirmReservation(Guid reservationId)
    {
        var reservation = FindReservation(reservationId);
        if (reservation.Status == ReservationStatus.Confirmed) return;
        if (reservation.Status != ReservationStatus.Reserved) throw new InventoryException("Cannot confirm released stock.");
        ReservedQuantity -= reservation.Quantity; OnHandQuantity -= reservation.Quantity; reservation.Confirm();
        _domainEvents.Add(new StockConfirmedDomainEvent(Id, ProductId, WarehouseId, reservation.Id, reservation.OrderId, reservation.Quantity));
    }
    private StockReservation FindReservation(Guid id) => _reservations.SingleOrDefault(x => x.Id == id)
        ?? throw new InventoryException("Reservation not found.");
    private static void ValidateQuantity(int quantity)
    {
        _ = new StockQuantity(quantity);
    }
}
