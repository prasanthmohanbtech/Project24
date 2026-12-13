using Project24.Inventory.Domain.Entities;
using Project24.Inventory.Domain.Enums;
namespace Project24.Inventory.Application.DTOs;
public sealed record InventoryDto(Guid Id, Guid ProductId, Guid WarehouseId, int OnHandQuantity, int ReservedQuantity, int AvailableQuantity)
{
    public static InventoryDto From(InventoryItem x) => new(x.Id,x.ProductId,x.WarehouseId,x.OnHandQuantity,x.ReservedQuantity,x.AvailableQuantity);
}
public sealed record WarehouseDto(Guid Id,string Code,string Name,string Location,bool IsActive);
public sealed record ReservationDto(Guid Id,Guid OrderId,int Quantity,ReservationStatus Status,DateTime CreatedAtUtc);
