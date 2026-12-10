namespace ShopQuest.Modules.Catalog.Domain;

public sealed class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = "";
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    private Product() { } // for EF Core

    public Product(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be positive.");
        }

        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stock), "Stock cannot be negative.");
        }

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Stock = stock;
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(newPrice), "Price must be positive.");
        }

        Price = newPrice;
    }
}
