namespace ShopQuest.Modules.Payments.Application.Ports;

using ShopQuest.Modules.Payments.Contracts;
using ShopQuest.Modules.Payments.Domain;

public sealed class ChargePaymentHandler(IPaymentGateway gateway, IPaymentRepository payments) : IPayments
{
    public async Task<PaymentOutcome> ChargeAsync(Guid orderId, decimal amount, string idempotencyKey, CancellationToken ct = default)
    {
        var existing = await payments.FindByKeyAsync(idempotencyKey, ct);
        if (existing is not null)
        {
            return ToOutcome(existing);
        }

        var payment = new Payment(orderId, amount, idempotencyKey);
        if (!await payments.TryReserveAsync(payment, ct))
        {
            var winner = await payments.FindByKeyAsync(idempotencyKey, ct);
            return winner is null ? PaymentOutcome.Pending : ToOutcome(winner);
        }

        var approved = await gateway.AuthorizeAsync(payment.IdempotencyKey, payment.Amount, ct);
        if (approved)
        {
            payment.Approve();
        }
        else
        {
            payment.Decline();
        }

        await payments.SaveAsync(payment, ct);
        return ToOutcome(payment);
    }

    public async Task<PaymentOutcome?> FindAsync(string idempotencyKey, CancellationToken ct = default)
    {
        var payment = await payments.FindByKeyAsync(idempotencyKey, ct);
        return payment is null ? null : ToOutcome(payment);
    }

    private static PaymentOutcome ToOutcome(Payment payment) => payment.Status switch
    {
        PaymentStatus.Approved => PaymentOutcome.Approved,
        PaymentStatus.Declined => PaymentOutcome.Declined,
        _ => PaymentOutcome.Pending,
    };
}
