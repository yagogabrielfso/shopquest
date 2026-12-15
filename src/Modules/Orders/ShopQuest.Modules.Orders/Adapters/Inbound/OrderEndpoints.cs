namespace ShopQuest.Modules.Orders.Adapters.Inbound;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

using ShopQuest.Modules.Orders.Application.Ports;

public static class OrderEndpoints
{
    public const string KeyHeader = "Idempotency-Key";
    public const int KeyMaxLength = 64;

    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/orders");
        g.MapPost("/", async (PlaceOrder cmd, PlaceOrderHandler h, CancellationToken ct) => ToHttp(await h.HandleAsync(cmd, ct)));
        g.MapPost("/{id:guid}/pay", async (Guid id, [FromHeader(Name = KeyHeader)] string? key, PayOrderHandler h, CancellationToken ct) =>
            key is { Length: > KeyMaxLength }
                ? Results.Problem($"{KeyHeader} has at most {KeyMaxLength} characters.", statusCode: StatusCodes.Status400BadRequest)
                : ToHttp(id, await h.HandleAsync(id, string.IsNullOrWhiteSpace(key) ? Guid.NewGuid().ToString("N") : key, ct)));
        return app;
    }

    private static IResult ToHttp(PlaceOrderResult r) => r.OrderId is { } id ? Results.Created($"/orders/{id}", new { id }) : Results.Problem(r.Problem, statusCode: StatusCodes.Status400BadRequest);
    private static IResult ToHttp(Guid id, PayOrderResult r) => !r.Found ? Results.NotFound() : r.Problem is null ? Results.Ok(new { id, status = r.Status?.ToString() }) : Results.Problem(r.Problem, statusCode: StatusCodes.Status409Conflict);
}
