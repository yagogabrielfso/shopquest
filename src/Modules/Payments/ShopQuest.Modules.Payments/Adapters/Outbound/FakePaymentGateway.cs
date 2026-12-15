namespace ShopQuest.Modules.Payments.Adapters.Outbound;

using ShopQuest.Modules.Payments.Application.Ports;

public sealed class FakePaymentGateway : IPaymentGateway
{
    public const decimal Limit = 1000m;

    public Task<bool> AuthorizeAsync(string idempotencyKey, decimal amount, CancellationToken ct = default) => Task.FromResult(amount <= Limit);
}
