namespace ShopQuest.Modules.Payments.Contracts;

public enum PaymentOutcome
{
    Approved,
    Declined,
}

public interface IPayments
{
    Task<PaymentOutcome> ChargeAsync(Guid orderId, decimal amount, CancellationToken ct = default);
}
