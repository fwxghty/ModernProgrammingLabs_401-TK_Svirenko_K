using System.Text;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Extensions;
using OnlineShop.Domain.Payments;
using OnlineShop.Domain.Services;
using OnlineShop.Domain.ValueObjects;

Console.OutputEncoding = Encoding.UTF8;

// 1. Action<string> logger
Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

// 2. Ініціалізація Publisher та двох Subscribers
var orderService = new OrderProcessingService(logger);
var notificationService = new NotificationService();
var loggingService = new LoggingService();

orderService.OrderPaid += notificationService.Handle;
orderService.OrderPaid += loggingService.Handle;

// 3. Predicate<Order> для перевірки великих замовлень (>= 5000)
Predicate<Order> isLargeOrderPredicate = order => order.TotalAmount >= 5000m;

// 4. Створення тестових даних
var customer = new Customer
{
    Name = "Свіренко Кирило Євгенович",
    Email = "k.svirenko@nupp.edu.ua",
    Address = new Address("Полтава", "Соборності", "42", "36000"),
    PhoneNumber = "+380501112233"
};

var laptop = new Product("Ноутбук ASUS Vivobook S 15 OLED", 34999.00m);
var mouse = new Product("Миша Logitech G Pro X Superlight 2", 5499.00m);
var headset = new Product("Гарнітура Razer BlackShark V2 X", 1899.00m);

var order1 = new Order(customer);
order1.AddItem(laptop, 1);
order1.AddItem(mouse, 1);

var order2 = new Order(customer);
order2.AddItem(headset, 1);

var orders = new List<Order> { order1, order2 };
var cardPayment = new CardPayment("4149499100008421");

// 5. Демонстрація роботи Func, Predicate, Extension Methods та Events
Console.WriteLine("=== Обробка замовлень ===\n");

foreach (var order in orders)
{
    // Використання extension method GetSummary()
    Console.WriteLine(order.GetSummary());

    // Перевірка через Predicate та extension method IsLargeOrder()
    bool isLargeByPredicate = isLargeOrderPredicate(order);
    bool isLargeByExtension = order.IsLargeOrder();
    Console.WriteLine($"Велике замовлення (>= 5000 грн)? Predicate: {isLargeByPredicate} | Extension: {isLargeByExtension}");

    // Вибір політики знижки (Func<decimal, decimal>) через лямбди
    Func<decimal, decimal> selectedPolicy = order.IsLargeOrder()
        ? DiscountPolicies.TwentyPercentDiscount
        : DiscountPolicies.TenPercentDiscount;

    orderService.CalculateFinalPrice(order, selectedPolicy);

    // Оплата замовлення та виклик події OrderPaid (спрацюють обидва підписники)
    orderService.ProcessPayment(order, cardPayment);
    Console.WriteLine(new string('-', 70));
}