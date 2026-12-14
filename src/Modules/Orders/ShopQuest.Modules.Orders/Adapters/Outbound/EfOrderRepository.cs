namespace ShopQuest.Modules.Orders.Adapters.Outbound;

using Microsoft.EntityFrameworkCore;

using ShopQuest.Modules.Orders.Application.Ports;
using ShopQuest.Modules.Orders.Domain;

public sealed class EfOrderRepository(OrdersDbContext db) : IOrderRepository
{
    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);
    }

    public Task<Order?> GetAsync(Guid id, CancellationToken ct = default) => db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct);
    public Task SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
