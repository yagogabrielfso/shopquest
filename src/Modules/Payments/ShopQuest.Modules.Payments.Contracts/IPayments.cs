namespace ShopQuest.Modules.Payments.Contracts;

public enum PaymentOutcome
{
    Approved,
    Declined,
    Pending,
}

public interface IPayments
{
    Task<PaymentOutcome> ChargeAsync(Guid orderId, decimal amount, string idempotencyKey, CancellationToken ct = default);
    Task<PaymentOutcome?> FindAsync(string idempotencyKey, CancellationToken ct = default);
}
