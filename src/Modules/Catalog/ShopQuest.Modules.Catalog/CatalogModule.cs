namespace ShopQuest.Modules.Catalog;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using ShopQuest.Modules.Catalog.Adapters.Outbound;
using ShopQuest.Modules.Catalog.Application.Ports;
using ShopQuest.Modules.Catalog.Contracts;

public static class CatalogModule
{
    public static IServiceCollection AddCatalog(this IServiceCollection services)
    {
        services.AddDbContext<CatalogDbContext>(o => o.UseInMemoryDatabase("catalog"));
        services.AddScoped<IProductRepository, EfProductRepository>();
        services.AddScoped<CreateProductHandler>();
        services.AddScoped<ListProductsHandler>();
        services.AddScoped<IProductPrices, CatalogPriceReader>();
        return services;
    }
}
// In Program.cs: builder.Services.AddCatalog(); ... app.MapCatalogEndpoints();
