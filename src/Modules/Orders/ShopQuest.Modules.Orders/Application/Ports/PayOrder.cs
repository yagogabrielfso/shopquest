namespace ShopQuest.Modules.Orders.Application.Ports;

using ShopQuest.Modules.Orders.Domain;
using ShopQuest.Modules.Payments.Contracts;

public sealed record PayOrderResult(bool Found, OrderStatus? Status, string? Problem);

public sealed class PayOrderHandler(IOrderRepository orders, IPayments payments)
{
    public async Task<PayOrderResult> HandleAsync(Guid orderId, CancellationToken ct = default)
    {
        var order = await orders.GetAsync(orderId, ct);
        if (order is null)
        {
            return new PayOrderResult(false, null, "Order not found.");
        }

        if (order.Status != OrderStatus.Placed)
        {
            return new PayOrderResult(true, order.Status, "Only a placed order can be paid.");
        }

        var outcome = await payments.ChargeAsync(order.Id, order.Total, ct);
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
