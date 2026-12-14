namespace ShopQuest.Modules.Catalog.Adapters.Outbound;

using Microsoft.EntityFrameworkCore;

using ShopQuest.Modules.Catalog.Contracts;

public sealed class CatalogPriceReader(CatalogDbContext db) : IProductPrices
{
    public async Task<IReadOnlyDictionary<Guid, decimal>> GetPricesAsync(IReadOnlyCollection<Guid> productIds, CancellationToken ct = default)
    {
        return await db.Products.AsNoTracking()
            .Where(p => productIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.Price, ct);
    }
}
