namespace ShopQuest.Modules.Payments.Adapters.Outbound;

using Microsoft.EntityFrameworkCore;

using Npgsql;

using ShopQuest.Modules.Payments.Application.Ports;
using ShopQuest.Modules.Payments.Domain;

public sealed class EfPaymentRepository(PaymentsDbContext db) : IPaymentRepository
{
    public Task<Payment?> FindByKeyAsync(string idempotencyKey, CancellationToken ct = default) => db.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, ct);

    public async Task<bool> TryReserveAsync(Payment payment, CancellationToken ct = default)
    {
        db.Payments.Add(payment);
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            db.Entry(payment).State = EntityState.Detached;
            return false;
        }
    }

    public Task SaveAsync(Payment payment, CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
