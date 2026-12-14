using Microsoft.EntityFrameworkCore;
using Project24.Inventory.Domain.Entities;
using Project24.Inventory.Application.Interfaces;
using Project24.Inventory.Application.Features;
using Project24.Inventory.Infrastructure.Persistence;
namespace Project24.Inventory.Infrastructure.Repositories;
public sealed class InventoryRepository(InventoryDbContext db):IInventoryRepository
{
    public Task<InventoryItem?> GetAsync(Guid id,CancellationToken ct)=>db.Items.Include(x=>x.Reservations).SingleOrDefaultAsync(x=>x.Id==id,ct);
    public Task<bool> ExistsAsync(Guid p,Guid w,CancellationToken ct)=>db.Items.AnyAsync(x=>x.ProductId==p&&x.WarehouseId==w,ct);
    public async Task AddAsync(InventoryItem item,CancellationToken ct)=>await db.Items.AddAsync(item,ct);
    public async Task<IReadOnlyList<InventoryItem>> GetByProductAsync(Guid p,CancellationToken ct)=>await db.Items.AsNoTracking().Where(x=>x.ProductId==p).ToListAsync(ct);
    public async Task<IReadOnlyList<InventoryItem>> GetLowStockAsync(int threshold,int limit,CancellationToken ct)=>await db.Items.AsNoTracking().Where(x=>x.OnHandQuantity-x.ReservedQuantity<=threshold).OrderBy(x=>x.OnHandQuantity-x.ReservedQuantity).ThenBy(x=>x.Id).Take(limit).ToListAsync(ct);
}
public sealed class WarehouseRepository(InventoryDbContext db):IWarehouseRepository
{
    public Task<Warehouse?> GetAsync(Guid id,CancellationToken ct)=>db.Warehouses.SingleOrDefaultAsync(x=>x.Id==id,ct);
    public Task<bool> ExistsByCodeAsync(string code,CancellationToken ct)=>db.Warehouses.AnyAsync(x=>x.Code==code,ct);
    public async Task AddAsync(Warehouse w,CancellationToken ct)=>await db.Warehouses.AddAsync(w,ct);
    public async Task<IReadOnlyList<Warehouse>> GetAllAsync(CancellationToken ct)=>await db.Warehouses.AsNoTracking().OrderBy(x=>x.Code).ToListAsync(ct);
}
public sealed class UnitOfWork(InventoryDbContext db):IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        foreach(var e in db.ChangeTracker.Entries<InventoryItem>().Where(e=>e.State is EntityState.Added or EntityState.Modified)) e.Property<Guid>("Version").CurrentValue=Guid.NewGuid();
        try { return await db.SaveChangesAsync(ct); }
        catch(DbUpdateConcurrencyException) { throw new InventoryConflictException("Concurrent stock update; retry request."); }
        catch(DbUpdateException e) when(e.InnerException is Microsoft.Data.Sqlite.SqliteException {SqliteExtendedErrorCode:2067}) { throw new InventoryConflictException("Duplicate inventory record."); }
    }
}
