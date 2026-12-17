namespace ShopQuest.Modules.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using ShopQuest.Modules.Catalog.Adapters.Outbound;
using ShopQuest.Modules.Catalog.Application.Ports;
using ShopQuest.Modules.Catalog.Contracts;

public static class CatalogModule
{
    public const string ConnectionStringName = "ShopQuest";
    public const string Schema = "catalog";

    public static IServiceCollection AddCatalog(this IServiceCollection services)
    {
        services.AddDbContext<CatalogDbContext>((sp, o) => o.UseNpgsql(
            sp.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName),
            npgsql => npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schema)));
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<ListProductsHandler>();
        services.AddScoped<IProductPrices, CatalogPriceReader>();
        return services;
    }

    public static async Task MigrateCatalogAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.MigrateAsync(ct);
    }
}
// In Program.cs: builder.Services.AddCatalog(); ... app.MapCatalogEndpoints();
