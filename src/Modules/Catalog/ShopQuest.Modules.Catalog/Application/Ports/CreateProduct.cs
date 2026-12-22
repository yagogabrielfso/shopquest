namespace ShopQuest.Modules.Catalog.Application.Ports;

using ShopQuest.Modules.Catalog.Domain;

public sealed record CreateProduct(string Name, decimal Price, int Stock);

public sealed class CreateProductHandler(IProductRepository repo, IProductListCache cache)
{
    public async Task<Guid> HandleAsync(CreateProduct cmd, CancellationToken ct = default)
    {
        var product = new Product(cmd.Name, cmd.Price, cmd.Stock);
        await repo.AddAsync(product, ct);
        // After the commit, never before; and not cancellable: the row is saved, the cached list must go (v0.5).
        await cache.InvalidateAsync(CancellationToken.None);
        return product.Id;
    }
}
