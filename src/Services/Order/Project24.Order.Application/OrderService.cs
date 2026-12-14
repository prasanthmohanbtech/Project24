using Project24.Order.Domain;
using Entity=Project24.Order.Domain.Order;
namespace Project24.Order.Application;
public sealed record LineDto(Guid ProductId,int Quantity,decimal UnitPrice);
public sealed record OrderDto(Guid Id,Guid CustomerId,string Status,DateTime CreatedAtUtc,IReadOnlyList<LineDto> Lines,decimal Total,string Currency);
public interface IOrderRepository { Task<Entity?> Find(Guid id,CancellationToken ct); Task<List<Entity>> List(Guid customerId,int page,CancellationToken ct); void Add(Entity order); Task Save(CancellationToken ct); }
public sealed class OrderService(IOrderRepository repository)
{
 static OrderDto Map(Entity x)=>new(x.Id,x.CustomerId,x.Status.ToString(),x.CreatedAtUtc,x.Lines.Select(l=>new LineDto(l.ProductId,l.Quantity,l.UnitPrice)).ToList(),x.Lines.Sum(l=>l.Quantity*l.UnitPrice),"INR");
 public async Task<OrderDto> Create(Guid customerId,IReadOnlyList<LineDto> lines,CancellationToken ct) { ArgumentNullException.ThrowIfNull(lines); var order=new Entity(customerId,lines.Select(l=>new OrderLine(l.ProductId,l.Quantity,l.UnitPrice))); repository.Add(order); await repository.Save(ct); return Map(order); }
 public async Task<OrderDto?> Get(Guid id,CancellationToken ct) { var x=await repository.Find(id,ct); return x is null?null:Map(x); }
 public async Task<IReadOnlyList<OrderDto>> List(Guid customerId,int page,CancellationToken ct) { if(page<1 || page>100000)throw new ArgumentException("Invalid page"); return (await repository.List(customerId,page,ct)).Select(Map).ToList(); }
 public async Task<OrderDto?> Transition(Guid id,bool pay,CancellationToken ct) { var x=await repository.Find(id,ct); if(x is null)return null; if(pay)x.Pay();else x.Cancel(); await repository.Save(ct);return Map(x); }
}
