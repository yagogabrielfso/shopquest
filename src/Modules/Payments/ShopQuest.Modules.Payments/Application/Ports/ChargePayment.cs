namespace ShopQuest.Modules.Payments.Application.Ports;

using ShopQuest.Modules.Payments.Contracts;
using ShopQuest.Modules.Payments.Domain;

public sealed class ChargePaymentHandler(IPaymentGateway gateway) : IPayments
{
    public async Task<PaymentOutcome> ChargeAsync(Guid orderId, decimal amount, CancellationToken ct = default)
    {
        var payment = new Payment(orderId, amount);
        var approved = await gateway.AuthorizeAsync(payment.Id, payment.Amount, ct);
        if (approved)
        {
            payment.Approve();
            return PaymentOutcome.Approved;
        }

        payment.Decline();
        return PaymentOutcome.Declined;
    }
}
