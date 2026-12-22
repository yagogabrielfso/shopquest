namespace ShopQuest.Modules.Catalog.Application.Ports;

// Cache-aside port for the product list. The use cases decide WHEN (read through on a list, drop after a change);
// the output adapter decides HOW (Redis, key, TTL, serialization, hit/miss metrics).
public interface IProductListCache
{
    Task<IReadOnlyList<ProductItem>> GetOrLoadAsync(Func<CancellationToken, Task<IReadOnlyList<ProductItem>>> load, CancellationToken ct = default);

    Task InvalidateAsync(CancellationToken ct = default);
}
