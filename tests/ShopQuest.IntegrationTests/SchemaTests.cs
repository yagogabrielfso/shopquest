namespace ShopQuest.IntegrationTests;

using Npgsql;

[Collection(PostgresDatabase.Name)]
public class SchemaTests(ShopQuestFactory factory)
{
    [Fact]
    public async Task EachModuleHasItsOwnSchema()
    {
        using var client = factory.CreateClient();   // starting the API applies the migrations
        await using var db = new NpgsqlConnection(factory.ConnectionString);
        await db.OpenAsync();
        await using var cmd = new NpgsqlCommand("SELECT table_schema || '.' || table_name FROM information_schema.tables WHERE table_schema IN ('catalog', 'orders', 'payments')", db);
        var tables = new List<string>();
        await using (var r = await cmd.ExecuteReaderAsync())
        {
            while (await r.ReadAsync())
            {
                tables.Add(r.GetString(0));
            }
        }

        Assert.Contains("catalog.Products", tables);
        Assert.Contains("orders.Orders", tables);
        Assert.Contains("payments.Payments", tables);
        foreach (var schema in new[] { "catalog", "orders", "payments" })
        {
            Assert.Contains($"{schema}.__EFMigrationsHistory", tables);
        }
    }
}
