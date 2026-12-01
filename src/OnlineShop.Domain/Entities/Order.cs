using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Interfaces;

namespace OnlineShop.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; }
    public Customer Customer { get; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(item => item.TotalPrice);

    public Order(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        Id = Guid.NewGuid();
        Customer = customer;
        Status = OrderStatus.New;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(Product product, int quantity)
    {
        EnsureOrderIsEditable();
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість товару повинна бути більшою за 0.");

        var existingItem = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
        }
        else
        {
            _items.Add(new OrderItem(product, quantity));
        }
    }

    public void RemoveItem(Guid productId)
    {
        EnsureOrderIsEditable();

        var item = _items.FirstOrDefault(i => i.Product.Id == productId)
            ?? throw new InvalidOperationException("Товар не знайдено у поточному замовленні.");

        _items.Remove(item);
    }

    public void Pay(IPaymentMethod paymentMethod)
    {
        ArgumentNullException.ThrowIfNull(paymentMethod);

        if (Status == OrderStatus.Paid)
            throw new InvalidOperationException("Замовлення вже оплачено. Повторна оплата заборонена.");

        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Неможливо оплатити скасоване замовлення.");

        if (_items.Count == 0)
            throw new InvalidOperationException("Неможливо оплатити порожнє замовлення.");

        paymentMethod.Pay(TotalAmount);
        Status = OrderStatus.Paid;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Paid)
            throw new InvalidOperationException("Оплачене замовлення не може бути скасоване напряму.");

        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Замовлення вже скасовано.");

        Status = OrderStatus.Cancelled;
    }

    private void EnsureOrderIsEditable()
    {
        if (Status != OrderStatus.New)
            throw new InvalidOperationException($"Зміна складу замовлення неможлива у статусі '{Status}'.");
    }
}