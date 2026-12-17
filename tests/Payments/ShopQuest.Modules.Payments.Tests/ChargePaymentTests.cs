namespace ShopQuest.Modules.Payments.Tests;

using ShopQuest.Modules.Payments.Application.Ports;
using ShopQuest.Modules.Payments.Contracts;
using ShopQuest.Modules.Payments.Domain;

public class ChargePaymentTests
{
    [Fact]
    public async Task SameKeyTwiceChargesOnce()
    {
        var gateway = new CountingGateway();
        var handler = new ChargePaymentHandler(gateway, new InMemoryPayments());
        var orderId = Guid.NewGuid();

        var first = await handler.ChargeAsync(orderId, 50m, "key-1");
        var second = await handler.ChargeAsync(orderId, 50m, "key-1");

        Assert.Equal(1, gateway.Calls);
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task DifferentKeysChargeTwice()
    {
        var gateway = new CountingGateway();
        var handler = new ChargePaymentHandler(gateway, new InMemoryPayments());
        var orderId = Guid.NewGuid();

        await handler.ChargeAsync(orderId, 50m, "key-1");
        await handler.ChargeAsync(orderId, 50m, "key-2");

        Assert.Equal(2, gateway.Calls);
    }

    [Fact]
    public async Task UnknownKeyHasNoOutcome()
    {
        var handler = new ChargePaymentHandler(new CountingGateway(), new InMemoryPayments());

        Assert.Null(await handler.FindAsync("never-used"));
    }

    private sealed class CountingGateway : IPaymentGateway
    {
        public int Calls { get; private set; }

        public Task<bool> AuthorizeAsync(string idempotencyKey, decimal amount, CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult(true);
        }
    }

    private sealed class InMemoryPayments : IPaymentRepository
    {
        private readonly Dictionary<string, Payment> _byKey = [];

        public Task<Payment?> FindByKeyAsync(string idempotencyKey, CancellationToken ct = default) => Task.FromResult(_byKey.GetValueOrDefault(idempotencyKey));

        public Task<bool> TryReserveAsync(Payment payment, CancellationToken ct = default) => Task.FromResult(_byKey.TryAdd(payment.IdempotencyKey, payment));

        public Task SaveAsync(Payment payment, CancellationToken ct = default) => Task.CompletedTask;
    }
}
