using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Exceptions;
using OnlineShop.Domain.Interfaces;

namespace OnlineShop.Domain.Entities;

public class Order
{
    public const decimal MaxOrderTotalLimit = 150_000m;
    private readonly List<OrderItem> _items = [];

    public Guid Id { get; init; }
    public required Customer Customer { get; init; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; init; }
    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();
    public decimal TotalAmount => _items.Sum(item => item.TotalPrice);

    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public Order(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        Id = Guid.NewGuid();
        Customer = customer;
        Status = OrderStatus.Created;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddItem(Product product, int quantity)
    {
        // 1. Валідація аргументів
        ArgumentNullException.ThrowIfNull(product);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity, nameof(quantity));

        // 2. Перевірка стану об'єкта (заборона зміни оплаченого або скасованого замовлення)
        EnsureOrderIsEditable();

        // 3. Бізнес-правило предметної області (додаткове завдання: DomainRuleViolationException)
        decimal projectedTotal = TotalAmount + (product.Price * quantity);
        if (projectedTotal > MaxOrderTotalLimit)
        {
            throw new DomainRuleViolationException(
                "MAX_ORDER_LIMIT_EXCEEDED",
                $"Загальна сума замовлення ({projectedTotal:F2} грн) перевищує максимально дозволений ліміт ({MaxOrderTotalLimit:F2} грн).");
        }

        // 4. Зміна стану лише після успішного проходження всіх перевірок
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

        // Якщо paymentMethod.Pay викине виняток, Status не зміниться на Paid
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

    public string GetStatusDescription() => Status switch
    {
        OrderStatus.Created => "Замовлення створено та очікує на оплату",
        OrderStatus.Paid => "Замовлення успішно оплачено",
        OrderStatus.Shipped => "Замовлення передано в службу доставки",
        OrderStatus.Delivered => "Замовлення доставлено отримувачу",
        OrderStatus.Cancelled => "Замовлення скасовано",
        _ => "Невідомий статус"
    };

    public string GetOrderCategory() => TotalAmount switch
    {
        < 500m => "Small",
        <= 4999m => "Medium",
        _ => "Large"
    };

    public string GetDeliveryOption() => this switch
    {
        { Status: OrderStatus.Paid, TotalAmount: >= 2000m } => "Free Delivery",
        { Status: OrderStatus.Cancelled } => "Delivery Cancelled",
        _ => "Standard Delivery"
    };

    private void EnsureOrderIsEditable()
    {
        if (Status != OrderStatus.Created)
            throw new InvalidOperationException($"Зміна складу замовлення неможлива у статусі '{Status}'.");
    }
}