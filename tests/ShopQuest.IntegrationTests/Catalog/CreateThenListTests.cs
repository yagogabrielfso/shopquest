namespace ShopQuest.IntegrationTests.Catalog;

using System.Net;
using System.Net.Http.Json;

using Microsoft.AspNetCore.Mvc.Testing;

public class CreateThenListTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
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
