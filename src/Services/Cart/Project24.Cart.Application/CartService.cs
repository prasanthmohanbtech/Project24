using Project24.Cart.Domain;
using CartEntity=Project24.Cart.Domain.Cart;
namespace Project24.Cart.Application;
public interface ICartRepository
{
    Task<CartEntity?> Find(Guid customerId,CancellationToken ct);
    void Add(CartEntity cart);
    Task Save(CancellationToken ct);
}
public sealed record LineDto(Guid ProductId,int Quantity,decimal UnitPrice);
public sealed record CartDto(Guid CustomerId,IReadOnlyList<LineDto> Lines,decimal Total,string Currency);
public sealed class CartService(ICartRepository repository)
{
    private static CartDto Map(CartEntity cart)=>new(cart.CustomerId,cart.Lines.Select(x=>new LineDto(x.ProductId,x.Quantity,x.UnitPrice)).ToList(),cart.Lines.Sum(x=>x.Quantity*x.UnitPrice),"INR");
    public async Task<CartDto> Get(Guid customerId,CancellationToken ct)=>Map(await repository.Find(customerId,ct) ?? new CartEntity(customerId));
    public async Task<CartDto> Set(Guid customerId,Guid productId,int quantity,decimal price,CancellationToken ct)
    {
        var cart=await repository.Find(customerId,ct);
        if(cart is null) { cart=new CartEntity(customerId); repository.Add(cart); }
        cart.Set(productId,quantity,price); await repository.Save(ct); return Map(cart);
    }
    public async Task Remove(Guid customerId,Guid? productId,CancellationToken ct)
    {
        var cart=await repository.Find(customerId,ct); if(cart is null) return;
        if(productId.HasValue) cart.Remove(productId.Value); else cart.Clear(); await repository.Save(ct);
    }
}
