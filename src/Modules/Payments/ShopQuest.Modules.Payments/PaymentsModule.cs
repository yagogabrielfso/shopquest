namespace ShopQuest.Modules.Payments;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using ShopQuest.Modules.Payments.Adapters.Outbound;
using ShopQuest.Modules.Payments.Application.Ports;
using ShopQuest.Modules.Payments.Contracts;

public static class PaymentsModule
{
    public static IServiceCollection AddPayments(this IServiceCollection services)
    {
        services.AddDbContext<PaymentsDbContext>(o => o.UseInMemoryDatabase("payments"));
        services.AddScoped<IPaymentRepository, EfPaymentRepository>();
        services.AddSingleton<IPaymentGateway, FakePaymentGateway>();
        services.AddScoped<IPayments, ChargePaymentHandler>();
        return services;
    }
}
