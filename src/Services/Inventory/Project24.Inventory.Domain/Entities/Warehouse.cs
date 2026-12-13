using Project24.Inventory.Domain.Exceptions;
namespace Project24.Inventory.Domain.Entities;
public sealed class Warehouse
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Location { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    private Warehouse() { }
    public Warehouse(string code, string name, string location)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(location))
            throw new InventoryException("Warehouse code, name and location are required.");
        Id = Guid.NewGuid(); Code = code.Trim().ToUpperInvariant(); Name = name.Trim(); Location = location.Trim(); IsActive = true;
    }
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}
