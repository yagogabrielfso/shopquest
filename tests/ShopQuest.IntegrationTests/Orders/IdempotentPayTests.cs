namespace ShopQuest.IntegrationTests.Orders;

using System.Globalization;
using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

public class IdempotentPayTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private sealed record OrderCreated(Guid Id);

    private sealed record OrderPaid(Guid Id, string Status);

    [Fact]
    public async Task RetriedPayWithTheSameKeyReturnsTheSameResult()
    {
        var client = factory.CreateClient();
        var orderId = await PlaceOrderAsync(client);

        var first = await PayAsync(client, orderId, "retry-1");
        var retry = await PayAsync(client, orderId, "retry-1");

        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal((await first.Content.ReadFromJsonAsync<OrderPaid>())!.Status, (await retry.Content.ReadFromJsonAsync<OrderPaid>())!.Status);
    }

    [Fact]
    public async Task PayingAPaidOrderWithANewKeyIsAConflict()
    {
        var client = factory.CreateClient();
        var orderId = await PlaceOrderAsync(client);

        await PayAsync(client, orderId, "first");
        var second = await PayAsync(client, orderId, "second");

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    private static async Task<HttpResponseMessage> PayAsync(HttpClient client, Guid orderId, string key)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri($"/orders/{orderId}/pay", UriKind.Relative));
        request.Headers.Add("Idempotency-Key", key);
        return await client.SendAsync(request);
    }

    private static async Task<Guid> PlaceOrderAsync(HttpClient client)
    {
        var created = await client.PostAsJsonAsync(new Uri("/products", UriKind.Relative), new { Name = "Mug", Price = 25m, Stock = 3 });
        var productId = Guid.Parse(created.Headers.Location!.ToString().Split('/')[^1], CultureInfo.InvariantCulture);
        var placed = await client.PostAsJsonAsync(new Uri("/orders", UriKind.Relative), new { Lines = new[] { new { ProductId = productId, Quantity = 1 } } });
        return (await placed.Content.ReadFromJsonAsync<OrderCreated>())!.Id;
    }
}
