namespace ShopQuest.IntegrationTests.Orders;

using System.Globalization;
using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

public class PlaceAndPayTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private sealed record OrderCreated(Guid Id);

    private sealed record OrderPaid(Guid Id, string Status);

    [Fact]
    public async Task OrderIsPricedFromTheCatalogAndPaid()
    {
        var client = factory.CreateClient();
        var productId = await CreateProductAsync(client, 25m);

        var placed = await client.PostAsJsonAsync(new Uri("/orders", UriKind.Relative), new { Lines = new[] { new { ProductId = productId, Quantity = 2 } } });
        Assert.Equal(HttpStatusCode.Created, placed.StatusCode);
        var order = await placed.Content.ReadFromJsonAsync<OrderCreated>();

        var paid = await client.PostAsync(new Uri($"/orders/{order!.Id}/pay", UriKind.Relative), null);
        Assert.Equal(HttpStatusCode.OK, paid.StatusCode);
        Assert.Equal("Paid", (await paid.Content.ReadFromJsonAsync<OrderPaid>())!.Status);
    }

    [Fact]
    public async Task OrderAboveTheGatewayLimitIsDeclined()
    {
        var client = factory.CreateClient();
        var productId = await CreateProductAsync(client, 600m);

        var placed = await client.PostAsJsonAsync(new Uri("/orders", UriKind.Relative), new { Lines = new[] { new { ProductId = productId, Quantity = 2 } } });
        var order = await placed.Content.ReadFromJsonAsync<OrderCreated>();

        var paid = await client.PostAsync(new Uri($"/orders/{order!.Id}/pay", UriKind.Relative), null);
        Assert.Equal("PaymentDeclined", (await paid.Content.ReadFromJsonAsync<OrderPaid>())!.Status);
    }

    [Fact]
    public async Task UnknownProductIsRejected()
    {
        var client = factory.CreateClient();
        var placed = await client.PostAsJsonAsync(new Uri("/orders", UriKind.Relative), new { Lines = new[] { new { ProductId = Guid.NewGuid(), Quantity = 1 } } });
        Assert.Equal(HttpStatusCode.BadRequest, placed.StatusCode);
    }

    private static async Task<Guid> CreateProductAsync(HttpClient client, decimal price)
    {
        var created = await client.PostAsJsonAsync(new Uri("/products", UriKind.Relative), new { Name = "Mug", Price = price, Stock = 3 });
        return Guid.Parse(created.Headers.Location!.ToString().Split('/')[^1], CultureInfo.InvariantCulture);
    }
}
