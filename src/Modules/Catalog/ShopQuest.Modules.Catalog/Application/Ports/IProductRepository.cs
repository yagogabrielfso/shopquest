namespace ShopQuest.Modules.Catalog.Application.Ports;

using ShopQuest.Modules.Catalog.Domain;

public interface IProductRepository
{
    Task AddAsync(Product product, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct = default);
    // TODO: GetByIdAsync when a use case needs it (not before: YAGNI)
}
