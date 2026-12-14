using Item = Project24.Notification.Domain.Notification;
namespace Project24.Notification.Application;
public interface INotificationRepository
{
    Task AddAsync(Item item, CancellationToken ct);
    Task<IReadOnlyList<Item>> ListAsync(Guid customerId, CancellationToken ct);
    Task<Item?> FindAsync(Guid customerId, Guid id, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
}
public sealed class NotificationService(INotificationRepository repository)
{
    public async Task<Item> CreateAsync(Guid customerId, string message, CancellationToken ct)
    {
        var item = new Item(customerId, message);
        await repository.AddAsync(item, ct); await repository.SaveAsync(ct); return item;
    }
    public Task<IReadOnlyList<Item>> ListAsync(Guid customerId, CancellationToken ct) => repository.ListAsync(customerId, ct);
    public async Task<bool> MarkReadAsync(Guid customerId, Guid id, CancellationToken ct)
    {
        var item = await repository.FindAsync(customerId, id, ct);
        if (item is null) return false;
        item.MarkRead(); await repository.SaveAsync(ct); return true;
    }
}
