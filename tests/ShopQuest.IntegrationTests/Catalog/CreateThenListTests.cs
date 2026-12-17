namespace ShopQuest.IntegrationTests.Catalog;

using System.Net;
using System.Net.Http.Json;

[Collection(PostgresDatabase.Name)]
public class CreateThenListTests(ShopQuestFactory factory)
{
    private sealed record ProductItem(Guid Id, string Name, decimal Price);

    [Fact]
    public async Task CreatedProductAppearsInTheList()
    {
        var client = factory.CreateClient();

        var created = await client.PostAsJsonAsync(new Uri("/products", UriKind.Relative), new { Name = "Mug", Price = 25m, Stock = 3 });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var list = await client.GetFromJsonAsync<List<ProductItem>>(new Uri("/products", UriKind.Relative));
        Assert.Contains(list!, p => p.Name == "Mug" && p.Price == 25m);
    }
}
