namespace ShopQuest.Modules.Catalog.Adapters.Outbound;

using System.Text.Json;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

using ShopQuest.Modules.Catalog.Application.Ports;

// Cache-aside over IDistributedCache (Redis in docker-compose): read the cache; on a miss read the database and
// fill the cache with a TTL. Redis is an optimisation, never a dependency: if it fails, the list comes from PostgreSQL.
public sealed partial class DistributedProductListCache(IDistributedCache cache, CatalogCacheMetrics metrics, ILogger<DistributedProductListCache> logger) : IProductListCache
{
    // Versioned key: when ProductItem changes shape, bump v1 so an old payload is never read into the new type.
    public const string Key = "catalog:products:v1";

    // Upper bound of a stale read if an invalidation is missed (Redis down when a product changed).
    public static readonly TimeSpan Ttl = TimeSpan.FromMinutes(5);

    private static readonly DistributedCacheEntryOptions Entry = new() { AbsoluteExpirationRelativeToNow = Ttl };

    public async Task<IReadOnlyList<ProductItem>> GetOrLoadAsync(Func<CancellationToken, Task<IReadOnlyList<ProductItem>>> load, CancellationToken ct = default)
    {
        var cached = await TryReadAsync(ct);
        if (cached is not null)
        {
            metrics.Hit(CatalogCacheMetrics.ProductList);
            LogHit(logger, Key);
            return cached;
        }

        metrics.Miss(CatalogCacheMetrics.ProductList);
        LogMiss(logger, Key);
        var items = await load(ct);
        await TryWriteAsync(items, ct);
        return items;
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        try
        {
            await cache.RemoveAsync(Key, ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            // The database change is already committed: do not fail the request, but the list may be stale up to the TTL.
            LogInvalidationFailed(logger, e, Key, Ttl);
        }
    }

    private async Task<IReadOnlyList<ProductItem>?> TryReadAsync(CancellationToken ct)
    {
        try
        {
            var bytes = await cache.GetAsync(Key, ct);
            return bytes is null ? null : JsonSerializer.Deserialize<List<ProductItem>>(bytes);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            LogCacheUnavailable(logger, e, Key);
            return null;
        }
    }

    private async Task TryWriteAsync(IReadOnlyList<ProductItem> items, CancellationToken ct)
    {
        try
        {
            await cache.SetAsync(Key, JsonSerializer.SerializeToUtf8Bytes(items), Entry, ct);
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            LogCacheUnavailable(logger, e, Key);
        }
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "Cache hit for {CacheKey}")]
    private static partial void LogHit(ILogger logger, string cacheKey);

    [LoggerMessage(Level = LogLevel.Debug, Message = "Cache miss for {CacheKey}: reading the database")]
    private static partial void LogMiss(ILogger logger, string cacheKey);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Cache unavailable for {CacheKey}: serving from the database")]
    private static partial void LogCacheUnavailable(ILogger logger, Exception exception, string cacheKey);

    [LoggerMessage(Level = LogLevel.Error, Message = "Could not invalidate {CacheKey}: the list may be stale for up to {Ttl}")]
    private static partial void LogInvalidationFailed(ILogger logger, Exception exception, string cacheKey, TimeSpan ttl);
}
