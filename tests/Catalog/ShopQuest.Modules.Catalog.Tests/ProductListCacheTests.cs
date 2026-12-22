namespace ShopQuest.Modules.Catalog.Tests;

using System.Diagnostics.Metrics;

using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

using ShopQuest.Modules.Catalog.Adapters.Outbound;
using ShopQuest.Modules.Catalog.Application.Ports;
using ShopQuest.Modules.Catalog.Domain;

// The real cache-aside adapter over an in-process IDistributedCache (same contract as Redis), and a repository
// that counts how many times the database was read.
public sealed class ProductListCacheTests : IDisposable
{
    private readonly ServiceProvider _services = new ServiceCollection().AddMetrics().BuildServiceProvider();
    private readonly CountingProducts _repo = new();
    private readonly CatalogCacheMetrics _metrics;
    private readonly DistributedProductListCache _cache;

    public ProductListCacheTests()
    {
        _metrics = new CatalogCacheMetrics(_services.GetRequiredService<IMeterFactory>());
        var memory = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
        _cache = new DistributedProductListCache(memory, _metrics, NullLogger<DistributedProductListCache>.Instance);
    }

    public void Dispose() => _services.Dispose();

    [Fact]
    public async Task SecondListIsServedFromCache()
    {
        _repo.Seed(new Product("Mug", 25m, 3));
        var list = new ListProductsHandler(_repo, _cache);

        var first = await list.HandleAsync();
        var second = await list.HandleAsync();

        Assert.Equal(1, _repo.ListCalls);   // the second call never reached the database
        Assert.Equal(first, second);
    }

    [Fact]
    public async Task PriceChangeInvalidatesCache()
    {
        var mug = _repo.Seed(new Product("Mug", 25m, 3));
        var list = new ListProductsHandler(_repo, _cache);
        await list.HandleAsync();   // miss: fills the cache with 25

        var changed = await new ChangeProductPriceHandler(_repo, _cache).HandleAsync(mug.Id, new ChangeProductPrice(30m));
        var after = await list.HandleAsync();

        Assert.True(changed.Found);
        Assert.Equal(2, _repo.ListCalls);   // the change removed the key, so the database was read again
        Assert.Equal(30m, Assert.Single(after).Price);
    }

    [Fact]
    public async Task NewProductInvalidatesCache()
    {
        _repo.Seed(new Product("Mug", 25m, 3));
        var list = new ListProductsHandler(_repo, _cache);
        await list.HandleAsync();

        await new CreateProductHandler(_repo, _cache).HandleAsync(new CreateProduct("Lamp", 40m, 2));
        var after = await list.HandleAsync();

        Assert.Equal(2, after.Count);
    }

    [Fact]
    public async Task HitsAndMissesAreCounted()
    {
        var results = new List<string>();
        using var listener = new MeterListener();
        listener.InstrumentPublished = (instrument, l) =>
        {
            if (instrument.Meter == _metrics.Meter && instrument.Name == CatalogCacheMetrics.LookupsName)
            {
                l.EnableMeasurementEvents(instrument);
            }
        };
        listener.SetMeasurementEventCallback<long>((_, _, tags, _) =>
        {
            foreach (var tag in tags)
            {
                if (tag.Key == CatalogCacheMetrics.ResultTag)
                {
                    results.Add((string)tag.Value!);
                }
            }
        });
        listener.Start();
        var list = new ListProductsHandler(_repo, _cache);

        await list.HandleAsync();
        await list.HandleAsync();
        await list.HandleAsync();

        Assert.Equal(["miss", "hit", "hit"], results);
    }

    private sealed class CountingProducts : IProductRepository
    {
        private readonly List<Product> _products = [];

        public int ListCalls { get; private set; }

        public Product Seed(Product product)
        {
            _products.Add(product);
            return product;
        }

        public Task AddAsync(Product product, CancellationToken ct = default)
        {
            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<Product>> ListAsync(CancellationToken ct = default)
        {
            ListCalls++;
            return Task.FromResult<IReadOnlyList<Product>>([.. _products]);
        }

        public Task<Product?> FindAsync(Guid id, CancellationToken ct = default) => Task.FromResult(_products.Find(p => p.Id == id));

        public Task SaveAsync(Product product, CancellationToken ct = default) => Task.CompletedTask;
    }
}
