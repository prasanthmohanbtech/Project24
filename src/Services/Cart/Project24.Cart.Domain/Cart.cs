namespace Project24.Cart.Domain;
public sealed class Cart
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid Version { get; private set; }
    public List<CartLine> Lines { get; private set; } = [];
    private Cart() { }
    public Cart(Guid customerId) { if(customerId == Guid.Empty) throw new ArgumentException("Customer required"); Id=Guid.NewGuid(); CustomerId=customerId; Version=Guid.NewGuid(); }
    public void Set(Guid productId,int quantity,decimal price)
    {
        if(productId==Guid.Empty || quantity<1 || quantity>999 || price<=0 || decimal.Round(price,2)!=price || price>100000000m) throw new ArgumentException("Invalid cart line");
        var line=Lines.SingleOrDefault(x=>x.ProductId==productId);
        if(line is null) Lines.Add(new CartLine(productId,quantity,price)); else line.Set(quantity,price);
        Version=Guid.NewGuid();
    }
    public void Remove(Guid productId) { Lines.RemoveAll(x=>x.ProductId==productId); Version=Guid.NewGuid(); }
    public void Clear() { Lines.Clear(); Version=Guid.NewGuid(); }
}
public sealed class CartLine
{
    public Guid ProductId {get; private set;}
    public int Quantity {get; private set;}
    public decimal UnitPrice {get; private set;}
    private CartLine() { }
    internal CartLine(Guid productId,int quantity,decimal price) { ProductId=productId; Set(quantity,price); }
    internal void Set(int quantity,decimal price) { Quantity=quantity; UnitPrice=price; }
}
