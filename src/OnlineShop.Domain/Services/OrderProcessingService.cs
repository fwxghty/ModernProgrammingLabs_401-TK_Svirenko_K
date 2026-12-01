using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Interfaces;

namespace OnlineShop.Domain.Services;

// Publisher
public class OrderProcessingService
{
    private readonly Action<string> _logger;

    public event EventHandler<Order>? OrderPaid;

    public OrderProcessingService(Action<string> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public decimal CalculateFinalPrice(Order order, Func<decimal, decimal> discountPolicy)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(discountPolicy);

        decimal finalPrice = discountPolicy(order.TotalAmount);
        _logger($"Розраховано ціну зі знижкою для замовлення #{order.Id.ToString()[..8]}: {finalPrice:F2} грн (було {order.TotalAmount:F2} грн)");
        return finalPrice;
    }

    public void ProcessPayment(Order order, IPaymentMethod paymentMethod)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(paymentMethod);

        _logger($"Початок обробки оплати замовлення #{order.Id.ToString()[..8]}...");
        order.Pay(paymentMethod);
        _logger($"Оплата замовлення #{order.Id.ToString()[..8]} завершена успішно.");

        // Сповіщення всіх підписників про подію OrderPaid
        OrderPaid?.Invoke(this, order);
    }
}

// Subscriber 1
public class NotificationService
{
    public void Handle(object? sender, Order order)
    {
        Console.WriteLine($"[NotificationService] Надіслано email/SMS клієнту {order.Customer.Name} ({order.Customer.Email}): " +
                          $"ваше замовлення #{order.Id.ToString()[..8]} на суму {order.TotalAmount:F2} грн оплачено!");
    }
}

// Subscriber 2
public class LoggingService
{
    public void Handle(object? sender, Order order)
    {
        Console.WriteLine($"[LoggingService] АУДИТ: Замовлення #{order.Id} переведено у статус '{order.Status}' о {DateTime.Now:HH:mm:ss}.");
    }
}