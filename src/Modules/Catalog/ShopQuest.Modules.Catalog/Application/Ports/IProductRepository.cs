namespace ShopQuest.Modules.Catalog.Application.Ports;

using ShopQuest.Modules.Catalog.Domain;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct = default);
    Task<Product?> FindAsync(Guid id, CancellationToken ct = default);
    Task SaveAsync(Product product, CancellationToken ct = default);
}
