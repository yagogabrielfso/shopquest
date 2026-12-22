namespace ShopQuest.Modules.Catalog.Application.Ports;

public sealed record ProductItem(Guid Id, string Name, decimal Price);

public sealed class ListProductsHandler(IProductRepository repo, IProductListCache cache)
{
    // Cache-aside: the database is read only on a miss (v0.5).
    public Task<IReadOnlyList<ProductItem>> HandleAsync(CancellationToken ct = default) => cache.GetOrLoadAsync(LoadAsync, ct);

    private async Task<IReadOnlyList<ProductItem>> LoadAsync(CancellationToken ct)
    {
        var products = await repo.ListAsync(ct);
        return products.Select(p => new ProductItem(p.Id, p.Name, p.Price)).ToList();
    }
}
