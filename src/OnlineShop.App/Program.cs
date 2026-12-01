using System.Text;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Interfaces;
using OnlineShop.Domain.Payments;
using OnlineShop.Domain.ValueObjects;

Console.OutputEncoding = Encoding.UTF8;

// 1. Створення Value Object (Address) та перевірка value equality
var address = new Address("Полтава", "Соборності", "42", "36000");
var sameAddress = new Address("Полтава", "Соборності", "42", "36000");
Console.WriteLine($"Перевірка Value Equality для Address: {address == sameAddress}\n");

// 2. Створення клієнта (з required, init та nullable PhoneNumber) та товарів
var customer = new Customer
{
    Name = "Свіренко Кирило Євгенович",
    Email = "k.svirenko@nupp.edu.ua",
    Address = address,
    PhoneNumber = null // Nullable reference type
};

var laptop = new Product("Ноутбук ASUS Vivobook S 15 OLED", 34999.00m);
var mouse = new Product("Миша Logitech G Pro X Superlight 2", 5499.00m);
var headset = new Product("Гарнітура Razer BlackShark V2 X", 1500.00m);

// 3. Формування першого замовлення та додавання позицій
var order1 = new Order(customer);
order1.AddItem(laptop, 1);
order1.AddItem(mouse, 1);
order1.AddItem(headset, 2);
order1.RemoveItem(headset.Id);

Console.WriteLine($"Замовлення #{order1.Id.ToString()[..8]} | Клієнт: {order1.Customer.Name}");
Console.WriteLine($"Адреса доставки: {order1.Customer.Address.City}, вул. {order1.Customer.Address.Street}, {order1.Customer.Address.Building} ({order1.Customer.Address.PostalCode})");
Console.WriteLine($"Телефон клієнта: {order1.Customer.PhoneNumber ?? "Не вказано"}");
Console.WriteLine($"Кількість позицій: {order1.Items.Count} | Сума до сплати: {order1.TotalAmount:F2} грн");
Console.WriteLine($"Категорія замовлення: {order1.GetOrderCategory()} | Доставка до оплати: {order1.GetDeliveryOption()}");

// 4. Оплата замовлення #1 карткою та перевірка Pattern Matching (Paid + TotalAmount >= 2000 -> Free Delivery)
IPaymentMethod paymentMethod = new CardPayment("4149499100008421");
order1.Pay(paymentMethod);
Console.WriteLine($"Статус #1: {order1.GetStatusDescription()}");
Console.WriteLine($"Умови доставки після оплати: {order1.GetDeliveryOption()}\n");

// 5. Формування другого замовлення (сума < 2000 грн) та оплата переказом
var order2 = new Order(customer);
order2.AddItem(headset, 1);

paymentMethod = new BankTransferPayment("UA213223130000026007233566001");
order2.Pay(paymentMethod);
Console.WriteLine($"Замовлення #{order2.Id.ToString()[..8]} | Сума: {order2.TotalAmount:F2} грн | Категорія: {order2.GetOrderCategory()}");
Console.WriteLine($"Статус #2: {order2.GetStatusDescription()} | Доставка: {order2.GetDeliveryOption()}\n");

// 6. Перевірка захисту інваріантів
Console.WriteLine("--- Перевірка захисту інваріантів ---");
try
{
    order1.Pay(paymentMethod);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Очікувана помилка]: {ex.Message}");
}

try
{
    var cancelledOrder = new Order(customer);
    cancelledOrder.AddItem(mouse, 1);
    cancelledOrder.Cancel();
    Console.WriteLine($"Статус скасованого замовлення: {cancelledOrder.GetStatusDescription()}");
    cancelledOrder.Pay(paymentMethod);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Очікувана помилка]: {ex.Message}");
}