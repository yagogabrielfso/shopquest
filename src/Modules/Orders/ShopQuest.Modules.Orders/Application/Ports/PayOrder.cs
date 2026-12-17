namespace ShopQuest.Modules.Orders.Application.Ports;

using ShopQuest.Modules.Orders.Domain;
using ShopQuest.Modules.Payments.Contracts;

public sealed record PayOrderResult(bool Found, OrderStatus? Status, string? Problem);

public sealed class PayOrderHandler(IOrderRepository orders, IPayments payments)
{
    public async Task<PayOrderResult> HandleAsync(Guid orderId, string idempotencyKey, CancellationToken ct = default)
    {
        var order = await orders.GetAsync(orderId, ct);
        if (order is null)
        {
            return new PayOrderResult(false, null, "Order not found.");
        }

        var key = $"{order.Id:N}:{idempotencyKey}";
        if (order.Status != OrderStatus.Placed)
        {
            var previous = await payments.FindAsync(key, ct);
            return previous is null
                ? new PayOrderResult(true, order.Status, "Only a placed order can be paid.")
                : new PayOrderResult(true, order.Status, null);
        }

        var outcome = await payments.ChargeAsync(order.Id, order.Total, key, ct);
        if (outcome == PaymentOutcome.Pending)
        {
            return new PayOrderResult(true, order.Status, "A payment with this key is in progress: retry with the same key.");
        }

        if (outcome == PaymentOutcome.Approved)
        {
            order.MarkPaid();
        }
        else
        {
            order.MarkPaymentDeclined();
        }

        await orders.SaveChangesAsync(ct);
        return new PayOrderResult(true, order.Status, null);
    }
}
