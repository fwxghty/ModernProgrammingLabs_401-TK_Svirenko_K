namespace OnlineShop.Domain.Entities;

public class Product
{
    public Guid Id { get; init; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public Product(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Назва товару не може бути порожньою.", nameof(name));

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price, nameof(price));

        Id = Guid.NewGuid();
        Name = name.Trim();
        Price = price;
    }

    public void UpdatePrice(decimal newPrice)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(newPrice, nameof(newPrice));
        Price = newPrice;
    }
}