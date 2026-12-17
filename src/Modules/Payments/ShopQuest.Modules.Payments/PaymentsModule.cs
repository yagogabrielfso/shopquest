namespace ShopQuest.Modules.Payments;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using ShopQuest.Modules.Payments.Adapters.Outbound;
using ShopQuest.Modules.Payments.Application.Ports;
using ShopQuest.Modules.Payments.Contracts;

public static class PaymentsModule
{
    public const string ConnectionStringName = "ShopQuest";
    public const string Schema = "payments";

    public static IServiceCollection AddPayments(this IServiceCollection services)
    {
        services.AddDbContext<PaymentsDbContext>((sp, o) => o.UseNpgsql(
            sp.GetRequiredService<IConfiguration>().GetConnectionString(ConnectionStringName),
            npgsql => npgsql.MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schema)));
        services.AddScoped<IPaymentRepository, EfPaymentRepository>();
        services.AddSingleton<IPaymentGateway, FakePaymentGateway>();
        services.AddScoped<IPayments, ChargePaymentHandler>();
        return services;
    }

    public static async Task MigratePaymentsAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<PaymentsDbContext>().Database.MigrateAsync(ct);
    }
}
