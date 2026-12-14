namespace ShopQuest.Modules.Payments.Domain;

public enum PaymentStatus
{
    Pending,
    Approved,
    Declined,
}

public sealed class Payment
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }

    public Payment(Guid orderId, decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfEqual(orderId, Guid.Empty);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Id = Guid.NewGuid();
        OrderId = orderId;
        Amount = amount;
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
