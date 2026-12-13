using Microsoft.EntityFrameworkCore;
using Project24.Inventory.Application.Interfaces;
using Project24.Inventory.Application.Features;
using Project24.Inventory.Infrastructure.Persistence;
using Project24.Inventory.Infrastructure.Repositories;
using Project24.Inventory.Domain.Exceptions;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen(); builder.Services.AddHealthChecks();
var path=Path.Combine(builder.Environment.ContentRootPath,"project24-inventory.db");
builder.Services.AddDbContext<InventoryDbContext>(o=>o.UseSqlite(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder {DataSource=path}.ToString()));
builder.Services.AddScoped<IInventoryRepository,InventoryRepository>(); builder.Services.AddScoped<IWarehouseRepository,WarehouseRepository>(); builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
builder.Services.AddScoped<InventoryCommandHandlers>(); builder.Services.AddScoped<InventoryQueryHandlers>();
var app=builder.Build();
using(var scope=app.Services.CreateScope()) { await scope.ServiceProvider.GetRequiredService<InventoryDbContext>().Database.EnsureCreatedAsync(); }
app.Use(async (ctx,next)=>{
    try { await next(ctx); }
    catch(Exception e) when(e is InventoryException or InventoryConflictException or InventoryNotFoundException) {
        ctx.Response.StatusCode=e is InventoryConflictException?409:e is InventoryNotFoundException?404:400;
        await ctx.Response.WriteAsJsonAsync(new {error=e.Message});
    }
});
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.MapControllers();app.MapHealthChecks("/health");app.Run();
