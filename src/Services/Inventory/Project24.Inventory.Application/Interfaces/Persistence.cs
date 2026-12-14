using Project24.Inventory.Domain.Entities;
namespace Project24.Inventory.Application.Interfaces;
public interface IInventoryRepository
{
    // Mutation reads must load the tracked aggregate including reservations.
    Task<InventoryItem?> GetAsync(Guid id, CancellationToken ct);
    Task<bool> ExistsAsync(Guid productId, Guid warehouseId, CancellationToken ct);
    Task AddAsync(InventoryItem item, CancellationToken ct);
    Task<IReadOnlyList<InventoryItem>> GetByProductAsync(Guid productId, CancellationToken ct);
    Task<IReadOnlyList<InventoryItem>> GetLowStockAsync(int threshold, int limit, CancellationToken ct);
}
public interface IWarehouseRepository
{
    Task<Warehouse?> GetAsync(Guid id, CancellationToken ct);
    Task<bool> ExistsByCodeAsync(string code, CancellationToken ct);
    Task AddAsync(Warehouse warehouse, CancellationToken ct);
    Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken ct);
}
public interface IUnitOfWork { Task<int> SaveChangesAsync(CancellationToken ct); }
