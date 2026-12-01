using OnlineShop.Domain.Entities;

namespace OnlineShop.Domain.Extensions;

public static class OrderExtensions
{
    // Додаткове завдання: C# 14 extension block
    extension(Order order)
    {
        public bool IsLargeOrder() => order.TotalAmount >= 5000m;
    }

    // Класичний extension method
    public static string GetSummary(this Order order)
    {
        return $"Замовлення #{order.Id.ToString()[..8]} | Клієнт: {order.Customer.Name} | " +
               $"Позицій: {order.Items.Count} | Сума: {order.TotalAmount:F2} грн | Статус: {order.Status}";
    }
}