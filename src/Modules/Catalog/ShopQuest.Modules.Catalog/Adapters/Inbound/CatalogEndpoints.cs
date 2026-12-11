namespace ShopQuest.Modules.Catalog.Adapters.Inbound;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

using ShopQuest.Modules.Catalog.Application.Ports;

public static class CatalogEndpoints
{
    public static IEndpointRouteBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/products");
        g.MapPost("/", async (CreateProduct cmd, CreateProductHandler h, CancellationToken ct) =>
            Results.Created($"/products/{await h.HandleAsync(cmd, ct)}", null));
        g.MapGet("/", async (ListProductsHandler h, CancellationToken ct) =>
            Results.Ok(await h.HandleAsync(ct)));
        return app;
    }
}
