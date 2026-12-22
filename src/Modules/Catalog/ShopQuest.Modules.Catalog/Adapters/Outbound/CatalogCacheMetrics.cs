namespace ShopQuest.Modules.Catalog.Adapters.Outbound;

using System.Diagnostics.Metrics;

// Hit/miss counter for the Catalog caches (System.Diagnostics.Metrics; v0.8 exports it with OpenTelemetry).
// Labels are a fixed, small set (cache name, hit|miss): never a product, order or customer id (cardinality).
public sealed class CatalogCacheMetrics
{
    public const string MeterName = "ShopQuest.Catalog";
    public const string LookupsName = "shopquest.catalog.cache.lookups";
    public const string ResultTag = "result";
    public const string CacheTag = "cache";
    public const string ProductList = "product-list";

    private readonly Counter<long> _lookups;

    public CatalogCacheMetrics(IMeterFactory meterFactory)
    {
        Meter = meterFactory.Create(MeterName);
        _lookups = Meter.CreateCounter<long>(LookupsName, unit: "{lookup}", description: "Catalog cache lookups by result (hit or miss).");
    }

    public Meter Meter { get; }

    public void Hit(string cache) => Record(cache, "hit");

    public void Miss(string cache) => Record(cache, "miss");

    private void Record(string cache, string result) =>
        _lookups.Add(1, new KeyValuePair<string, object?>(CacheTag, cache), new KeyValuePair<string, object?>(ResultTag, result));
}
