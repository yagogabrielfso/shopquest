namespace ShopQuest.Modules.Catalog.Application.Ports;

using ShopQuest.Modules.Catalog.Domain;

public sealed record CreateProduct(string Name, decimal Price, int Stock);

public sealed class CreateProductHandler(IProductRepository repo)
{
    public async Task<Guid> HandleAsync(CreateProduct cmd, CancellationToken ct = default)
    {
        var product = new Product(cmd.Name, cmd.Price, cmd.Stock);
        await repo.AddAsync(product, ct);
        return product.Id;
    }
}
