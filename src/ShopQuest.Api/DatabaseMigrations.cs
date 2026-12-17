namespace ShopQuest.Api;

using ShopQuest.Modules.Catalog;
using ShopQuest.Modules.Orders;
using ShopQuest.Modules.Payments;

internal static class DatabaseMigrations
{
    // Development only: every module applies its own migrations when the API starts.
    // Other environments run a migration bundle in the pipeline, before the new version goes live.
    public static async Task MigrateModulesInDevelopmentAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        await app.Services.MigrateCatalogAsync();
        await app.Services.MigrateOrdersAsync();
        await app.Services.MigratePaymentsAsync();
    }
}
