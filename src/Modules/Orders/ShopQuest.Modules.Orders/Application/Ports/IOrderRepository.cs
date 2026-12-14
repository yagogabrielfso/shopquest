namespace ShopQuest.Modules.Orders.Application.Ports;

using ShopQuest.Modules.Orders.Domain;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<Order?> GetAsync(Guid id, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
