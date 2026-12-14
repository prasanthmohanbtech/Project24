namespace Project24.Order.Domain;
public enum OrderStatus { Pending, Paid, Cancelled }
public sealed class Order
{
 public Guid Id {get;private set;} = Guid.NewGuid();
 public Guid CustomerId {get;private set;}
 public Guid Version {get;private set;} = Guid.NewGuid();
 public DateTime CreatedAtUtc {get;private set;} = DateTime.UtcNow;
 public OrderStatus Status {get;private set;}
 public List<OrderLine> Lines {get;private set;} = [];
 private Order() {}
 public Order(Guid customerId,IEnumerable<OrderLine> lines) { CustomerId=customerId; Lines=lines.ToList(); if(customerId==Guid.Empty || Lines.Count==0 || Lines.Count>100 || Lines.Select(x=>x.ProductId).Distinct().Count()!=Lines.Count) throw new ArgumentException("Invalid order"); }
 public void Pay() { if(Status==OrderStatus.Paid)return; if(Status!=OrderStatus.Pending)throw new InvalidOperationException("Order cannot be paid"); Status=OrderStatus.Paid; Version=Guid.NewGuid(); }
 public void Cancel() { if(Status==OrderStatus.Cancelled)return; if(Status!=OrderStatus.Pending)throw new InvalidOperationException("Paid orders require refund workflow"); Status=OrderStatus.Cancelled; Version=Guid.NewGuid(); }
}
public sealed class OrderLine
{
 public Guid ProductId {get;private set;}
 public int Quantity {get;private set;}
 public decimal UnitPrice {get;private set;}
 private OrderLine() {}
 public OrderLine(Guid productId,int quantity,decimal unitPrice) { if(productId==Guid.Empty || quantity<1 || quantity>999 || unitPrice<=0 || unitPrice>100000000m || decimal.Round(unitPrice,2)!=unitPrice)throw new ArgumentException("Invalid order line"); ProductId=productId; Quantity=quantity; UnitPrice=unitPrice; }
}
