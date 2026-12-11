namespace ShopQuest.Modules.Catalog.Application.Ports;

public sealed record ProductItem(Guid Id, string Name, decimal Price);

public sealed class ListProductsHandler(IProductRepository repo)
{
    public async Task<IReadOnlyList<ProductItem>> HandleAsync(CancellationToken ct = default)
    {
        var products = await repo.ListAsync(ct);
        return products.Select(p => new ProductItem(p.Id, p.Name, p.Price)).ToList();
    }
}
