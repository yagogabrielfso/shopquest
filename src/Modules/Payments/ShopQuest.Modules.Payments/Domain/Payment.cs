namespace ShopQuest.Modules.Payments.Domain;

public enum PaymentStatus
{
    Pending,
    Approved,
    Declined,
}

public sealed class Payment
{
    public const int KeyMaxLength = 128;

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public string IdempotencyKey { get; private set; }
    public PaymentStatus Status { get; private set; }

    public Payment(Guid orderId, decimal amount, string idempotencyKey)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(orderId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        ArgumentException.ThrowIfNullOrWhiteSpace(idempotencyKey);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(idempotencyKey.Length, KeyMaxLength, nameof(idempotencyKey));
        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
        IdempotencyKey = idempotencyKey;
        Status = PaymentStatus.Pending;
    }

    public void Approve() => Settle(PaymentStatus.Approved);
    public void Decline() => Settle(PaymentStatus.Declined);

    private void Settle(PaymentStatus result)
    {
        if (Status != PaymentStatus.Pending)
        {
            throw new InvalidOperationException("A payment is settled only once.");
        }

        Status = result;
    }
}
