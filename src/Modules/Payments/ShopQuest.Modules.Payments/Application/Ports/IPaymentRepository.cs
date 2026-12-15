namespace ShopQuest.Modules.Payments.Application.Ports;

using ShopQuest.Modules.Payments.Domain;

public interface IPaymentRepository
{
    Task<Payment?> FindByKeyAsync(string idempotencyKey, CancellationToken ct = default);
    Task AddAsync(Payment payment, CancellationToken ct = default);
}
