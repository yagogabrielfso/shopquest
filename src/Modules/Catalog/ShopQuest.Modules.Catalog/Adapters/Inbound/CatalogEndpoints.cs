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
        g.MapPut("/{id:guid}/price", async (Guid id, ChangeProductPrice cmd, ChangeProductPriceHandler h, CancellationToken ct) =>
            ToHttp(await h.HandleAsync(id, cmd, ct)));
        return app;
    }

    private static IResult ToHttp(ChangeProductPriceResult r) => !r.Found ? Results.NotFound() : r.Problem is null ? Results.NoContent() : Results.Problem(r.Problem, statusCode: StatusCodes.Status400BadRequest);
}
