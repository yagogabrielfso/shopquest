namespace ShopQuest.IntegrationTests.Catalog;

using System.Globalization;
using System.Net;
using System.Net.Http.Json;

using Npgsql;

[Collection(PostgresDatabase.Name)]
public class CachedListEndToEndTests(ShopQuestFactory factory)
{
    private static readonly Uri Products = new("/products", UriKind.Relative);

    private sealed record ProductItem(Guid Id, string Name, decimal Price);

    [Fact]
    public async Task SecondListIsServedFromCache()
    {
        var client = factory.CreateClient();
        var id = await CreateAsync(client, "Cached kettle", 50m);
        await client.GetFromJsonAsync<List<ProductItem>>(Products);   // miss: PostgreSQL → Redis

        // Change the row behind the API's back: only a list served from Redis still shows the old price.
        await using (var db = new NpgsqlConnection(factory.ConnectionString))
        {
            await db.OpenAsync();
            await using var cmd = new NpgsqlCommand("""UPDATE catalog."Products" SET "Price" = 99 WHERE "Id" = @id""", db);
            cmd.Parameters.AddWithValue("id", id);
            Assert.Equal(1, await cmd.ExecuteNonQueryAsync());
        }

        var second = await client.GetFromJsonAsync<List<ProductItem>>(Products);

        Assert.Equal(50m, Assert.Single(second!, p => p.Id == id).Price);
    }

    [Fact]
    public async Task PriceChangeInvalidatesCache()
    {
        var client = factory.CreateClient();
        var id = await CreateAsync(client, "Repriced teapot", 25m);
        await client.GetFromJsonAsync<List<ProductItem>>(Products);   // fills Redis with 25

        var changed = await client.PutAsJsonAsync(new Uri($"/products/{id}/price", UriKind.Relative), new { Price = 30m });
        var after = await client.GetFromJsonAsync<List<ProductItem>>(Products);

        Assert.Equal(HttpStatusCode.NoContent, changed.StatusCode);
        Assert.Equal(30m, Assert.Single(after!, p => p.Id == id).Price);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, string name, decimal price)
    {
        var created = await client.PostAsJsonAsync(Products, new { Name = name, Price = price, Stock = 1 });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        return Guid.Parse(created.Headers.Location!.ToString().Split('/')[^1], CultureInfo.InvariantCulture);
    }
}
