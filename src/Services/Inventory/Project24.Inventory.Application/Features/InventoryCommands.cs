using Project24.Inventory.Application.Abstractions;
using Project24.Inventory.Application.Interfaces;
using Project24.Inventory.Domain.Entities;
using Project24.Inventory.Domain.Exceptions;
namespace Project24.Inventory.Application.Features;
public sealed record CreateWarehouseCommand(string Code,string Name,string Location) : ICommand<Guid>;
public sealed record CreateInventoryItemCommand(Guid ProductId,Guid WarehouseId) : ICommand<Guid>;
public sealed record AddStockCommand(Guid InventoryItemId,int Quantity) : ICommand<bool>;
public sealed record ReserveStockCommand(Guid InventoryItemId,Guid OrderId,int Quantity) : ICommand<Guid>;
public sealed record ReleaseStockCommand(Guid InventoryItemId,Guid ReservationId) : ICommand<bool>;
public sealed record ConfirmReservationCommand(Guid InventoryItemId,Guid ReservationId) : ICommand<bool>;
public sealed class InventoryNotFoundException(string message) : Exception(message) { }
public sealed class InventoryConflictException(string message) : Exception(message) { }
public sealed class InventoryCommandHandlers(IInventoryRepository inventory,IWarehouseRepository warehouses,IUnitOfWork uow) :
    ICommandHandler<CreateWarehouseCommand,Guid>, ICommandHandler<CreateInventoryItemCommand,Guid>,
    ICommandHandler<AddStockCommand,bool>, ICommandHandler<ReserveStockCommand,Guid>,
    ICommandHandler<ReleaseStockCommand,bool>, ICommandHandler<ConfirmReservationCommand,bool>
{
    public async Task<Guid> HandleAsync(CreateWarehouseCommand c,CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var warehouse = new Warehouse(c.Code,c.Name,c.Location);
        if (await warehouses.ExistsByCodeAsync(warehouse.Code,ct)) throw new InventoryConflictException("Warehouse code already exists.");
        await warehouses.AddAsync(warehouse,ct);
        await uow.SaveChangesAsync(ct);
        return warehouse.Id;
    }
    public async Task<Guid> HandleAsync(CreateInventoryItemCommand c,CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        var item = new InventoryItem(c.ProductId,c.WarehouseId);
        var warehouse = await warehouses.GetAsync(c.WarehouseId,ct) ?? throw new InventoryNotFoundException("Warehouse not found.");
        if (!warehouse.IsActive) throw new InventoryException("Warehouse is inactive.");
        if (await inventory.ExistsAsync(c.ProductId,c.WarehouseId,ct)) throw new InventoryConflictException("Inventory item already exists.");
        await inventory.AddAsync(item,ct);
        await uow.SaveChangesAsync(ct);
        return item.Id;
    }
    private async Task<InventoryItem> Load(Guid id,CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        return await inventory.GetAsync(id,ct) ?? throw new InventoryNotFoundException("Inventory item not found.");
    }
    public async Task<bool> HandleAsync(AddStockCommand c,CancellationToken ct)
    {
        var item = await Load(c.InventoryItemId,ct);
        item.AddStock(c.Quantity);
        await uow.SaveChangesAsync(ct);
        return true;
    }
    public async Task<Guid> HandleAsync(ReserveStockCommand c,CancellationToken ct)
    {
        var item = await Load(c.InventoryItemId,ct);
        var id = item.ReserveStock(c.OrderId,c.Quantity);
        await uow.SaveChangesAsync(ct);
        return id;
    }
    public async Task<bool> HandleAsync(ReleaseStockCommand c,CancellationToken ct)
    {
        var item = await Load(c.InventoryItemId,ct);
        item.ReleaseStock(c.ReservationId);
        await uow.SaveChangesAsync(ct);
        return true;
    }
    public async Task<bool> HandleAsync(ConfirmReservationCommand c,CancellationToken ct)
    {
        var item = await Load(c.InventoryItemId,ct);
        item.ConfirmReservation(c.ReservationId);
        await uow.SaveChangesAsync(ct);
        return true;
    }
}
