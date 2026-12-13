using Project24.Inventory.Application.Abstractions;
using Project24.Inventory.Application.DTOs;
using Project24.Inventory.Application.Interfaces;
using Project24.Inventory.Domain.Exceptions;
namespace Project24.Inventory.Application.Features;
public sealed record GetInventoryItemQuery(Guid Id) : IQuery<InventoryDto?>;
public sealed record GetProductStockQuery(Guid ProductId) : IQuery<IReadOnlyList<InventoryDto>>;
public sealed record GetLowStockQuery(int Threshold = 10,int Limit = 100) : IQuery<IReadOnlyList<InventoryDto>>;
public sealed record GetWarehousesQuery : IQuery<IReadOnlyList<WarehouseDto>>;
public sealed record GetReservationQuery(Guid InventoryItemId,Guid ReservationId) : IQuery<ReservationDto?>;
public sealed class InventoryQueryHandlers(IInventoryRepository inventory,IWarehouseRepository warehouses) :
    IQueryHandler<GetInventoryItemQuery,InventoryDto?>, IQueryHandler<GetProductStockQuery,IReadOnlyList<InventoryDto>>,
    IQueryHandler<GetLowStockQuery,IReadOnlyList<InventoryDto>>, IQueryHandler<GetWarehousesQuery,IReadOnlyList<WarehouseDto>>,
    IQueryHandler<GetReservationQuery,ReservationDto?>
{
    public async Task<InventoryDto?> HandleAsync(GetInventoryItemQuery q,CancellationToken ct)
    {
        var item = await inventory.GetAsync(q.Id,ct);
        return item is null ? null : InventoryDto.From(item);
    }
    public async Task<IReadOnlyList<InventoryDto>> HandleAsync(GetProductStockQuery q,CancellationToken ct) =>
        (await inventory.GetByProductAsync(q.ProductId,ct)).Select(InventoryDto.From).ToArray();
    public async Task<IReadOnlyList<InventoryDto>> HandleAsync(GetLowStockQuery q,CancellationToken ct)
    {
        if (q.Threshold < 0 || q.Limit is < 1 or > 100) throw new InventoryException("Invalid threshold or limit.");
        return (await inventory.GetLowStockAsync(q.Threshold,q.Limit,ct)).Select(InventoryDto.From).ToArray();
    }
    public async Task<IReadOnlyList<WarehouseDto>> HandleAsync(GetWarehousesQuery q,CancellationToken ct) =>
        (await warehouses.GetAllAsync(ct)).Select(x => new WarehouseDto(x.Id,x.Code,x.Name,x.Location,x.IsActive)).ToArray();
    public async Task<ReservationDto?> HandleAsync(GetReservationQuery q,CancellationToken ct)
    {
        var item = await inventory.GetAsync(q.InventoryItemId,ct);
        var r = item?.Reservations.SingleOrDefault(x => x.Id == q.ReservationId);
        return r is null ? null : new ReservationDto(r.Id,r.OrderId,r.Quantity,r.Status,r.CreatedAtUtc);
    }
}
