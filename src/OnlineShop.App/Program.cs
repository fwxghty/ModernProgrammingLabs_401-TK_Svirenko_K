using System.Text;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Exceptions;
using OnlineShop.Domain.Interfaces;
using OnlineShop.Domain.Payments;
using OnlineShop.Domain.Services;
using OnlineShop.Domain.ValueObjects;

Console.OutputEncoding = Encoding.UTF8;

// Допоміжний клас платіжного методу, що імітує збій банку
var failingPayment = new FailingPaymentMethod();
var validPayment = new CardPayment("4149499100008421");

Action<string> logger = msg => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {msg}");
var orderService = new OrderProcessingService(logger);

bool orderPaidEventFired = false;
orderService.OrderPaid += (_, order) =>
{
    orderPaidEventFired = true;
    Console.WriteLine($"[EVENT OrderPaid] Подія спрацювала для замовлення #{order.Id.ToString()[..8]}!");
};

var customer = new Customer
{
    Name = "Свіренко Кирило Євгенович",
    Email = "k.svirenko@nupp.edu.ua",
    Address = new Address("Полтава", "Соборності", "42", "36000"),
    PhoneNumber = "+380501112233"
};

var laptop = new Product("Ноутбук ASUS Vivobook S 15 OLED", 34999.00m);
var mouse = new Product("Миша Logitech G Pro X Superlight 2", 5499.00m);

// --- 1. Коректна операція + використання int.TryParse для числового введення ---
Console.WriteLine("=== 1. Коректна операція та TryParse ===");
var order = new Order(customer);
order.AddItem(laptop, 1);

Console.Write("Введіть кількість мишок для додавання до замовлення (наприклад, 2): ");
string? input = Console.ReadLine();

if (int.TryParse(input, out int parsedQuantity))
{
    try
    {
        order.AddItem(mouse, parsedQuantity);
        Console.WriteLine($"Успішно додано {parsedQuantity} шт. товару '{mouse.Name}'.");
    }
    catch (Exception ex) when (ex is ArgumentOutOfRangeException or DomainRuleViolationException)
    {
        Console.WriteLine($"Помилка валідації: {ex.Message}");
    }
}
else
{
    Console.WriteLine("Некоректний формат числа (TryParse повернув false). Додано 1 шт. за замовчуванням.");
    order.AddItem(mouse, 1);
}

Console.WriteLine($"Order status: {order.Status} | Order items count: {order.Items.Count} | Total: {order.TotalAmount:F2} грн\n");

// --- 2. Некоректна операція №1: створення товару з некоректними даними (ArgumentException / ArgumentOutOfRangeException) ---
Console.WriteLine("=== 2. Некоректна операція #1: Валідація Product ===");
try
{
    Console.WriteLine("Operation: new Product(\"\", -500)");
    var invalidProduct = new Product("", -500m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}\n");
}

// --- 3. Некоректна операція №2: додавання від'ємної кількості товару (ArgumentOutOfRangeException) ---
Console.WriteLine("=== 3. Некоректна операція #2: AddItem(quantity = -2) ===");
try
{
    Console.WriteLine("Operation: order.AddItem(mouse, -2)");
    order.AddItem(mouse, -2);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
}
finally
{
    Console.WriteLine($"State check -> Order status: {order.Status}, Order items count: {order.Items.Count}\n");
}

// --- 4. Некоректна операція №3: порушення бізнес-правила ліміту замовлення (DomainRuleViolationException) ---
Console.WriteLine("=== 4. Некоректна операція #3: Перевищення ліміту суми замовлення ===");
try
{
    Console.WriteLine("Operation: order.AddItem(laptop, 5)");
    order.AddItem(laptop, 5);
}
catch (DomainRuleViolationException ex)
{
    Console.WriteLine($"Error ({ex.GetType().Name} [{ex.RuleCode}]): {ex.Message}");
}
finally
{
    Console.WriteLine($"State check -> Order status: {order.Status}, Order items count: {order.Items.Count}, Total: {order.TotalAmount:F2} грн\n");
}

// --- 5. Перевірка невдалої оплати: стан не змінюється, подія OrderPaid НЕ виникає ---
Console.WriteLine("=== 5. Перевірка невдалої оплати та події OrderPaid ===");
try
{
    Console.WriteLine("Operation: orderService.ProcessPayment(order, failingPayment)");
    orderService.ProcessPayment(order, failingPayment);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
}
Console.WriteLine($"State check -> Order status: {order.Status} | OrderPaid event fired: {orderPaidEventFired}\n");

// --- 6. Успішна оплата та спроба змінити/повторно оплатити вже оплачене замовлення (InvalidOperationException) ---
Console.WriteLine("=== 6. Успішна оплата та захист стану оплаченого замовлення ===");
orderService.ProcessPayment(order, validPayment);
Console.WriteLine($"State check -> Order status: {order.Status} | OrderPaid event fired: {orderPaidEventFired}");

try
{
    Console.WriteLine("Operation: order.AddItem(mouse, 1) після оплати");
    order.AddItem(mouse, 1);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
}

try
{
    Console.WriteLine("Operation: order.Pay(validPayment) повторно");
    order.Pay(validPayment);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error ({ex.GetType().Name}): {ex.Message}");
}

// Допоміжна реалізація платіжного методу з помилкою
file class FailingPaymentMethod : IPaymentMethod
{
    public string MethodName => "Failing Payment Gateway";
    public void Pay(decimal amount)
    {
        throw new InvalidOperationException("Платіжний шлюз відхилив транзакцію: недостатньо коштів на рахунку.");
    }
}
