namespace ShopQuest.Modules.Orders;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using ShopQuest.Modules.Orders.Adapters.Outbound;
using ShopQuest.Modules.Orders.Application.Ports;

public static class OrdersModule
{
    public const string ConnectionStringName = "ShopQuest";
    public const string Schema = "orders";

    public static IServiceCollection AddOrders(this IServiceCollection services)
    {
        services.AddDbContext<OrdersDbContext>((sp, o) => o.UseNpgsql(
            sp.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName),
            npgsql => npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schema)));
        services.AddScoped<IOrderRepository, EfOrderRepository>();
        services.AddScoped<PlaceOrderHandler>();
        services.AddScoped<PayOrderHandler>();
        return services;
    }

    public static async Task MigrateOrdersAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<OrdersDbContext>().Database.MigrateAsync(ct);
    }
}
