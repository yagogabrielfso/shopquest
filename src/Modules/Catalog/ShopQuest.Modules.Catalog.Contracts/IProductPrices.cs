namespace ShopQuest.Modules.Catalog.Contracts;

public interface IProductPrices
{
    Task<IReadOnlyDictionary<Guid, decimal>> GetPricesAsync(IReadOnlyCollection<Guid> productIds, CancellationToken ct = default);
}
