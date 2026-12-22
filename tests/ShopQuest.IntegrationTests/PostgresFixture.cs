namespace ShopQuest.IntegrationTests;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

using Testcontainers.PostgreSql;
using Testcontainers.Redis;

// One real PostgreSQL and one real Redis (in Docker) for the whole test run. The API starts in Development, so it
// applies the migrations of every module on startup, exactly like a developer machine.
public sealed class ShopQuestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _db = new PostgreSqlBuilder("postgres:17").Build();
    private readonly RedisContainer _redis = new RedisBuilder("redis:7-alpine").Build();

    public string ConnectionString => _db.GetConnectionString();

    public Task InitializeAsync() => Task.WhenAll(_db.StartAsync(), _redis.StartAsync());

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _redis.DisposeAsync();
        await _db.DisposeAsync();
        await DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        // Added last, so it wins over appsettings.Development.json (which points at docker-compose).
        builder.ConfigureAppConfiguration(c => c.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:ShopQuest"] = ConnectionString,
            ["ConnectionStrings:Redis"] = _redis.GetConnectionString(),
        }));
    }
}

[CollectionDefinition(Name)]
public sealed class PostgresDatabase : ICollectionFixture<ShopQuestFactory>
{
    public const string Name = "PostgreSQL";
}
