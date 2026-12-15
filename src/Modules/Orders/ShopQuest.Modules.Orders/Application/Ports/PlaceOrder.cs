namespace ShopQuest.Modules.Orders.Application.Ports;

using ShopQuest.Modules.Catalog.Contracts;
using ShopQuest.Modules.Orders.Domain;

public sealed record PlaceOrderLine(Guid ProductId, int Quantity);

public sealed record PlaceOrder(IReadOnlyList<PlaceOrderLine> Lines);

public sealed record PlaceOrderResult(Guid? OrderId, string? Problem)
{
    public static PlaceOrderResult Placed(Guid id) => new(id, null);

    public static PlaceOrderResult Rejected(string problem) => new(null, problem);
}

public sealed class PlaceOrderHandler(IProductPrices prices, IOrderRepository orders)
{
    public async Task<PlaceOrderResult> HandleAsync(PlaceOrder cmd, CancellationToken ct = default)
    {
        var invalid = cmd.Lines.Count == 0 || cmd.Lines.Any(l => l.Quantity <= 0);
        if (invalid)
        {
            return PlaceOrderResult.Rejected("An order needs at least one line, each with a positive quantity.");
        }

        var ids = cmd.Lines.Select(l => l.ProductId).Distinct().ToList();
        var known = await prices.GetPricesAsync(ids, ct);
        if (ids.Any(id => !known.ContainsKey(id)))
        {
            return PlaceOrderResult.Rejected("One or more products do not exist in the catalog.");
        }

        var order = Order.Place(cmd.Lines.Select(l => new OrderLine(l.ProductId, l.Quantity, known[l.ProductId])).ToList());
        await orders.AddAsync(order, ct);
        return PlaceOrderResult.Placed(order.Id);
    }
}
