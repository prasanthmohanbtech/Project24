using Microsoft.AspNetCore.Mvc;
using Project24.Inventory.Application.Features;
namespace Project24.Inventory.Api.Controllers;
[ApiController,Route("api/inventory")]
public sealed class InventoryController(InventoryCommandHandlers commands,InventoryQueryHandlers queries):ControllerBase
{
    [HttpPost("warehouses")] public async Task<IActionResult> Warehouse(CreateWarehouseCommand c,CancellationToken ct)=>Ok(new {id=await commands.HandleAsync(c,ct)});
    [HttpGet("warehouses")] public async Task<IActionResult> Warehouses(CancellationToken ct)=>Ok(await queries.HandleAsync(new GetWarehousesQuery(),ct));
    [HttpPost] public async Task<IActionResult> Create(CreateInventoryItemCommand c,CancellationToken ct)=>Ok(new {id=await commands.HandleAsync(c,ct)});
    [HttpGet("{id:guid}")] public async Task<IActionResult> Get(Guid id,CancellationToken ct){var x=await queries.HandleAsync(new GetInventoryItemQuery(id),ct);return x is null?NotFound():Ok(x);}
    [HttpGet("product/{id:guid}")] public async Task<IActionResult> Product(Guid id,CancellationToken ct)=>Ok(await queries.HandleAsync(new GetProductStockQuery(id),ct));
    [HttpGet("low-stock")] public async Task<IActionResult> Low(CancellationToken ct,int threshold=10,int limit=100)=>Ok(await queries.HandleAsync(new GetLowStockQuery(threshold,limit),ct));
    [HttpPost("add-stock")] public async Task<IActionResult> Add(AddStockCommand c,CancellationToken ct)=>Ok(await commands.HandleAsync(c,ct));
    [HttpPost("reserve")] public async Task<IActionResult> Reserve(ReserveStockCommand c,CancellationToken ct)=>Ok(new {id=await commands.HandleAsync(c,ct)});
    [HttpPost("release")] public async Task<IActionResult> Release(ReleaseStockCommand c,CancellationToken ct)=>Ok(await commands.HandleAsync(c,ct));
    [HttpPost("confirm")] public async Task<IActionResult> Confirm(ConfirmReservationCommand c,CancellationToken ct)=>Ok(await commands.HandleAsync(c,ct));
    [HttpGet("{id:guid}/reservations/{reservationId:guid}")] public async Task<IActionResult> Reservation(Guid id,Guid reservationId,CancellationToken ct){var x=await queries.HandleAsync(new GetReservationQuery(id,reservationId),ct);return x is null?NotFound():Ok(x);}
}
