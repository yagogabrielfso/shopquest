namespace ShopQuest.Modules.Orders.Domain;

public enum OrderStatus
{
    Placed,
    Paid,
    PaymentDeclined,
}

public sealed class Order
{
    private readonly List<OrderLine> _lines = [];

    public Guid Id { get; private set; }
    public OrderStatus Status { get; private set; }
    public IReadOnlyList<OrderLine> Lines => _lines;
    public decimal Total => _lines.Sum(l => l.LineTotal);

    private Order() { } // for EF Core

    public static Order Place(IReadOnlyCollection<OrderLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentOutOfRangeException.ThrowIfZero(lines.Count, nameof(lines));
        var order = new Order { Id = Guid.NewGuid(), Status = OrderStatus.Placed };
        order._lines.AddRange(lines);
        return order;
    }

    public void MarkPaid() => Settle(OrderStatus.Paid);
    public void MarkPaymentDeclined() => Settle(OrderStatus.PaymentDeclined);

    private void Settle(OrderStatus result)
    {
        if (Status != OrderStatus.Placed)
        {
            throw new InvalidOperationException("Only a placed order can be paid or declined.");
        }

        Status = result;
    }
}
