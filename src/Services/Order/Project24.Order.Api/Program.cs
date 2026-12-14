using Microsoft.EntityFrameworkCore;
using Project24.Order.Application;
using Project24.Order.Infrastructure;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();builder.Services.AddHealthChecks();
builder.Services.AddDbContext<OrderDb>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("OrderDatabase")??$"Data Source={Path.Combine(builder.Environment.ContentRootPath,"project24-order.db")}"));
builder.Services.AddScoped<IOrderRepository,OrderRepository>();builder.Services.AddScoped<OrderService>();
var app=builder.Build();
app.Use(async(context,next)=>{try{await next();}catch(ArgumentException ex){if(context.Response.HasStarted)throw;await Results.Problem(ex.Message,statusCode:400).ExecuteAsync(context);}catch(InvalidOperationException ex){if(context.Response.HasStarted)throw;await Results.Problem(ex.Message,statusCode:409).ExecuteAsync(context);}catch(DbUpdateConcurrencyException){if(context.Response.HasStarted)throw;await Results.Problem("Concurrent order update",statusCode:409).ExecuteAsync(context);}});
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
using(var scope=app.Services.CreateScope())await scope.ServiceProvider.GetRequiredService<OrderDb>().Database.EnsureCreatedAsync();
app.MapHealthChecks("/health");
app.MapPost("/api/orders",async(CreateOrder request,OrderService service,CancellationToken ct)=>{var order=await service.Create(request.CustomerId,request.Lines,ct);return Results.Created($"/api/orders/{order.Id}",order);});
app.MapGet("/api/orders/{id:guid}",async(Guid id,OrderService service,CancellationToken ct)=>{var order=await service.Get(id,ct);return order is null?Results.NotFound():Results.Ok(order);});
app.MapGet("/api/orders/customer/{customerId:guid}",(Guid customerId,OrderService service,CancellationToken ct,int page=1)=>service.List(customerId,page,ct));
app.MapPost("/api/orders/{id:guid}/cancel",async(Guid id,OrderService service,CancellationToken ct)=>{var order=await service.Transition(id,false,ct);return order is null?Results.NotFound():Results.Ok(order);});
if(app.Environment.IsDevelopment())app.MapPost("/api/orders/{id:guid}/simulate-payment",async(Guid id,OrderService service,CancellationToken ct)=>{var order=await service.Transition(id,true,ct);return order is null?Results.NotFound():Results.Ok(order);});
app.Run();
public sealed record CreateOrder(Guid CustomerId,IReadOnlyList<LineDto> Lines);
