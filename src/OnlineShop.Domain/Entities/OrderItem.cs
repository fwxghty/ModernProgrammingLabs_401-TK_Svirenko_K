namespace OnlineShop.Domain.Entities;

public class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; }
    public decimal TotalPrice => UnitPrice * Quantity;

    internal OrderItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість товару повинна бути більшою за 0.");

        Product = product;
        UnitPrice = product.Price;
        Quantity = quantity;
    }

    internal void IncreaseQuantity(int additionalQuantity)
    {
        if (additionalQuantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(additionalQuantity), "Додаткова кількість повинна бути більшою за 0.");

        Quantity += additionalQuantity;
    }
}