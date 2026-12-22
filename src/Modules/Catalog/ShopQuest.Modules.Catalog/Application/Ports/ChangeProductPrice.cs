namespace ShopQuest.Modules.Catalog.Application.Ports;

public sealed record ChangeProductPrice(decimal Price);

public sealed record ChangeProductPriceResult(bool Found, string? Problem = null);

public sealed class ChangeProductPriceHandler(IProductRepository repo, IProductListCache cache)
{
    public async Task<ChangeProductPriceResult> HandleAsync(Guid id, ChangeProductPrice cmd, CancellationToken ct = default)
    {
        var product = await repo.FindAsync(id, ct);
        if (product is null)
        {
            return new ChangeProductPriceResult(false);
        }

        try
        {
            product.ChangePrice(cmd.Price);   // the domain keeps the rule: price > 0
        }
        catch (ArgumentOutOfRangeException)
        {
            return new ChangeProductPriceResult(true, "Price must be positive.");
        }

        await repo.SaveAsync(product, ct);
        // After the commit, never before; and not cancellable: the row is saved, the cached list must go (v0.5).
        await cache.InvalidateAsync(CancellationToken.None);
        return new ChangeProductPriceResult(true);
    }
}
