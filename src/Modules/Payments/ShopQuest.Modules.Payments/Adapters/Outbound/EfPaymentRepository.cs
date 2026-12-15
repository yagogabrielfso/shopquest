namespace ShopQuest.Modules.Payments.Adapters.Outbound;

using Microsoft.EntityFrameworkCore;

using ShopQuest.Modules.Payments.Application.Ports;
using ShopQuest.Modules.Payments.Domain;

public sealed class EfPaymentRepository(PaymentsDbContext db) : IPaymentRepository
{
    public Task<Payment?> FindByKeyAsync(string idempotencyKey, CancellationToken ct = default) => db.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, ct);

    public async Task AddAsync(Payment payment, CancellationToken ct = default)
    {
        db.Payments.Add(payment);
        await db.SaveChangesAsync(ct);
    }
}
