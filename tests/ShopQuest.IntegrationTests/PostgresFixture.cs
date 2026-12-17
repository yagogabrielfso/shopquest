namespace ShopQuest.IntegrationTests;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

using Testcontainers.PostgreSql;

// One real PostgreSQL (in Docker) for the whole test run. The API starts in Development, so it applies the
// migrations of every module on startup, exactly like a developer machine.
public sealed class ShopQuestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17").Build();

    public string ConnectionString => _db.GetConnectionString();

    public Task InitializeAsync() => _db.StartAsync();

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _db.DisposeAsync();
        await DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        // Added last, so it wins over appsettings.Development.json (which points at docker-compose).
        builder.ConfigureAppConfiguration(c => c.AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:ShopQuest"] = ConnectionString }));
    }
}

[CollectionDefinition(Name)]
public sealed class PostgresDatabase : ICollectionFixture<ShopQuestFactory>
{
    public const string Name = "PostgreSQL";
}
