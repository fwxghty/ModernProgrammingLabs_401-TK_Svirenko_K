namespace OnlineShop.Domain.Entities;

public class OrderItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }
    public decimal TotalPrice => Product.Price * Quantity;

    public OrderItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));

        Product = product;
        Quantity = quantity;
    }

    public void IncreaseQuantity(int additionalQuantity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(additionalQuantity, nameof(additionalQuantity));
        Quantity += additionalQuantity;
    }
}