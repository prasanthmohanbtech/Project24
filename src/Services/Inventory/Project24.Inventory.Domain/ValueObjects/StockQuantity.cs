using Project24.Inventory.Domain.Exceptions;
namespace Project24.Inventory.Domain.ValueObjects;
public sealed record StockQuantity
{
    public int Value { get; }
    public StockQuantity(int value)
    {
        if (value <= 0) throw new InventoryException("Quantity must be positive.");
        Value = value;
    }
}
