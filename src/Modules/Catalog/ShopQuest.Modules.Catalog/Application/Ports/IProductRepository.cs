namespace ShopQuest.Modules.Catalog.Application.Ports;

using ShopQuest.Modules.Catalog.Domain;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct = default);
}
