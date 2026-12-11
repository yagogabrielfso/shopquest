namespace ShopQuest.Modules.Catalog.Adapters.Outbound;

using Microsoft.EntityFrameworkCore;

using ShopQuest.Modules.Catalog.Application.Ports;
using ShopQuest.Modules.Catalog.Domain;

public sealed class EfProductRepository(CatalogDbContext db) : IProductRepository
{
    public async Task AddAsync(Product product, CancellationToken ct = default)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct = default)
    {
        return await db.Products.AsNoTracking().ToListAsync(ct);
    }
}
