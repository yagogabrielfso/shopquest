namespace ShopQuest.IntegrationTests.Orders;

using System.Globalization;
using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

using ShopQuest.Modules.Payments.Application.Ports;

[Collection(PostgresDatabase.Name)]
public class ConcurrentPayTests(ShopQuestFactory factory)
{
    private sealed record OrderCreated(Guid Id);

    [Fact]
    public async Task ConcurrentPayWithTheSameKeyChargesOnce()
    {
        var gateway = new SlowCountingGateway();
        using var app = factory.WithWebHostBuilder(b => b.ConfigureTestServices(s => s.RemoveAll<IPaymentGateway>().AddSingleton<IPaymentGateway>(gateway)));
        var client = app.CreateClient();
        var orderId = await PlaceOrderAsync(client);

        var responses = await Task.WhenAll(PayAsync(client, orderId, "double-click"), PayAsync(client, orderId, "double-click"));

        Assert.Equal(1, gateway.Calls);
        Assert.Contains(responses, r => r.StatusCode == HttpStatusCode.OK);
        Assert.All(responses, r => Assert.True(r.StatusCode is HttpStatusCode.OK or HttpStatusCode.Conflict));
        Assert.Equal(HttpStatusCode.OK, (await PayAsync(client, orderId, "double-click")).StatusCode);
    }

    private static async Task<HttpResponseMessage> PayAsync(HttpClient client, Guid orderId, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"/orders/{orderId}/pay", UriKind.Relative));
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }

    private static async Task<Guid> PlaceOrderAsync(HttpClient client)
    {
        var created = await client.PostAsJsonAsync(new Uri("/products", UriKind.Relative), new { Name = "Lamp", Price = 40m, Stock = 2 });
        var productId = Guid.Parse(created.Headers.Location!.ToString().Split('/')[^1], CultureInfo.InvariantCulture);
        var placed = await client.PostAsJsonAsync(new Uri("/orders", UriKind.Relative), new { Lines = new[] { new { ProductId = productId, Quantity = 1 } } });
        return (await placed.Content.ReadFromJsonAsync<OrderCreated>())!.Id;
    }

    // Slow on purpose: both requests are inside ChargeAsync at the same time, like a double click.
    private sealed class SlowCountingGateway : IPaymentGateway
    {
        private int _calls;

        public int Calls => _calls;

        public async Task<bool> AuthorizeAsync(string idempotencyKey, decimal amount, CancellationToken ct = default)
        {
            Interlocked.Increment(ref _calls);
            await Task.Delay(300, ct);
            return true;
        }
    }
}
