using Xunit;
using Project24.Inventory.Domain.Entities;
using Project24.Inventory.Domain.Enums;
using Project24.Inventory.Domain.Events;
using Project24.Inventory.Domain.Exceptions;
using Project24.Inventory.Domain.ValueObjects;
namespace Project24.Inventory.Domain.UnitTests;
public sealed class InventoryTests
{
    private static InventoryItem Item(int stock = 100)
    {
        var item = new InventoryItem(Guid.NewGuid(), Guid.NewGuid());
        item.AddStock(stock);
        item.ClearDomainEvents();
        return item;
    }
    [Fact] public void NewItemIsEmpty() { var x = new InventoryItem(Guid.NewGuid(), Guid.NewGuid()); Assert.Equal(0, x.AvailableQuantity); }
    [Fact] public void EmptyProductRejected() => Assert.Throws<InventoryException>(() => new InventoryItem(Guid.Empty, Guid.NewGuid()));
    [Fact] public void EmptyWarehouseRejected() => Assert.Throws<InventoryException>(() => new InventoryItem(Guid.NewGuid(), Guid.Empty));
    [Theory][InlineData(0)][InlineData(-1)] public void InvalidQuantity(int q) => Assert.Throws<InventoryException>(() => new StockQuantity(q));
    [Fact] public void ValueEquality() => Assert.Equal(new StockQuantity(10), new StockQuantity(10));
    [Fact] public void AddStockRaisesEvent() { var x = Item(); x.AddStock(5); Assert.Equal(105, x.OnHandQuantity); Assert.Equal(5, Assert.IsType<StockAddedDomainEvent>(Assert.Single(x.DomainEvents)).Quantity); }
    [Fact] public void OverflowRejected() { var x = Item(int.MaxValue); Assert.Throws<InventoryException>(() => x.AddStock(1)); Assert.Equal(int.MaxValue, x.OnHandQuantity); Assert.Empty(x.DomainEvents); }
    [Theory][InlineData(0)][InlineData(-1)] public void InvalidAdd(int q) { var x = Item(); Assert.Throws<InventoryException>(() => x.AddStock(q)); Assert.Equal(100, x.OnHandQuantity); }
    [Fact] public void ReserveRaisesEvent() { var x = Item(); var order = Guid.NewGuid(); var id = x.ReserveStock(order, 10); Assert.Equal(90, x.AvailableQuantity); Assert.Equal(100, x.OnHandQuantity); Assert.Equal(10, x.ReservedQuantity); var e = Assert.IsType<StockReservedDomainEvent>(Assert.Single(x.DomainEvents)); Assert.Equal(id, e.ReservationId); Assert.Equal(order, e.OrderId); }
    [Fact] public void ReserveRetryIsIdempotent() { var x = Item(); var order = Guid.NewGuid(); Assert.Equal(x.ReserveStock(order, 10), x.ReserveStock(order, 10)); Assert.Equal(10, x.ReservedQuantity); Assert.Single(x.Reservations); Assert.Single(x.DomainEvents); }
    [Fact] public void ConflictingRetryRejected() { var x = Item(); var order = Guid.NewGuid(); x.ReserveStock(order, 10); Assert.Throws<InventoryException>(() => x.ReserveStock(order, 11)); Assert.Equal(10, x.ReservedQuantity); Assert.Single(x.DomainEvents); }
    [Fact] public void InsufficientStockRejected() { var x = Item(); Assert.Throws<InventoryException>(() => x.ReserveStock(Guid.NewGuid(), 101)); Assert.Empty(x.Reservations); Assert.Empty(x.DomainEvents); }
    [Fact] public void EmptyOrderRejected() { var x = Item(); Assert.Throws<InventoryException>(() => x.ReserveStock(Guid.Empty, 1)); }
    [Theory][InlineData(0)][InlineData(-1)] public void InvalidReservation(int q) { var x = Item(); Assert.Throws<InventoryException>(() => x.ReserveStock(Guid.NewGuid(), q)); }
    [Fact] public void FullStockReservation() { var x = Item(); x.ReserveStock(Guid.NewGuid(), 100); Assert.Equal(0, x.AvailableQuantity); }
    [Fact] public void ConfirmOnce() { var x = Item(); var id = x.ReserveStock(Guid.NewGuid(), 10); x.ClearDomainEvents(); x.ConfirmReservation(id); x.ConfirmReservation(id); Assert.Equal(90, x.OnHandQuantity); Assert.Equal(0, x.ReservedQuantity); Assert.Equal(ReservationStatus.Confirmed, Assert.Single(x.Reservations).Status); Assert.IsType<StockConfirmedDomainEvent>(Assert.Single(x.DomainEvents)); }
    [Fact] public void ReleaseOnce() { var x = Item(); var id = x.ReserveStock(Guid.NewGuid(), 10); x.ClearDomainEvents(); x.ReleaseStock(id); x.ReleaseStock(id); Assert.Equal(100, x.AvailableQuantity); Assert.Equal(0, x.ReservedQuantity); Assert.Equal(ReservationStatus.Released, Assert.Single(x.Reservations).Status); Assert.IsType<StockReleasedDomainEvent>(Assert.Single(x.DomainEvents)); }
    [Fact] public void CannotConfirmReleased() { var x = Item(); var id = x.ReserveStock(Guid.NewGuid(), 10); x.ReleaseStock(id); Assert.Throws<InventoryException>(() => x.ConfirmReservation(id)); }
    [Fact] public void CannotReleaseConfirmed() { var x = Item(); var id = x.ReserveStock(Guid.NewGuid(), 10); x.ConfirmReservation(id); Assert.Throws<InventoryException>(() => x.ReleaseStock(id)); }
    [Fact] public void CannotReuseReleasedOrder() { var x = Item(); var order = Guid.NewGuid(); x.ReleaseStock(x.ReserveStock(order, 10)); Assert.Throws<InventoryException>(() => x.ReserveStock(order, 10)); }
    [Fact] public void UnknownReservationRejected() { var x = Item(); Assert.Throws<InventoryException>(() => x.ConfirmReservation(Guid.NewGuid())); Assert.Throws<InventoryException>(() => x.ReleaseStock(Guid.NewGuid())); }
    [Fact] public void ClearEventsPreservesStock() { var x = Item(); x.ReserveStock(Guid.NewGuid(), 10); x.ClearDomainEvents(); Assert.Empty(x.DomainEvents); Assert.Equal(90, x.AvailableQuantity); }
    [Fact] public void WarehouseNormalizesCode() { var w = new Warehouse(" chn ", " Chennai ", " India "); Assert.Equal("CHN", w.Code); Assert.Equal("Chennai", w.Name); Assert.Equal("India", w.Location); Assert.True(w.IsActive); }
    [Theory][InlineData("", "Name", "Location")][InlineData("Code", "", "Location")][InlineData("Code", "Name", "")] public void WarehouseRequiresFields(string code, string name, string location) => Assert.Throws<InventoryException>(() => new Warehouse(code, name, location));
    [Fact] public void WarehouseActivation() { var w = new Warehouse("CHN", "Chennai", "India"); w.Deactivate(); Assert.False(w.IsActive); w.Activate(); Assert.True(w.IsActive); }
}
