namespace ShopQuest.Modules.Orders;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using ShopQuest.Modules.Orders.Adapters.Outbound;
using ShopQuest.Modules.Orders.Application.Ports;

public static class OrdersModule
{
    public static IServiceCollection AddOrders(this IServiceCollection services)
    {
        services.AddDbContext<OrdersDbContext>(o => o.UseInMemoryDatabase("orders"));
        services.AddScoped<IOrderRepository, EfOrderRepository>();
        services.AddScoped<PlaceOrderHandler>();
        services.AddScoped<PayOrderHandler>();
        return services;
    }
}
