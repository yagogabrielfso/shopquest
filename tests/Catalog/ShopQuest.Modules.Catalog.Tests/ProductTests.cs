namespace ShopQuest.Modules.Catalog.Tests;

using ShopQuest.Modules.Catalog.Domain;

public class ProductTests
{
    [Fact]
    public void ProductWithZeroPriceIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Product("Mug", 0m, 1));
    }

    [Fact]
    public void ProductWithValidDataIsCreated()
    {
        var product = new Product("Mug", 25m, 3);
        Assert.Equal("Mug", product.Name);
        Assert.Equal(25m, product.Price);
    }
}
