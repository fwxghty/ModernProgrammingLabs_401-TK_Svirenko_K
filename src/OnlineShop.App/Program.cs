using System.Text;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Interfaces;
using OnlineShop.Domain.Payments;

Console.OutputEncoding = Encoding.UTF8;

// 1. Создание клиента и товаров
var customer = new Customer("Свіренко Кирило Євгенович", "k.svirenko@nupp.edu.ua");
var laptop = new Product("Ноутбук ASUS Vivobook S 15 OLED", 34999.00m);
var mouse = new Product("Миша Logitech G Pro X Superlight 2", 5499.00m);
var headset = new Product("Гарнітура Razer BlackShark V2 X", 2199.00m);

// 2. Формирование первого заказа (композиция Order -> OrderItem)
var order1 = new Order(customer);
order1.AddItem(laptop, 1);
order1.AddItem(mouse, 1);
order1.AddItem(headset, 2);
order1.RemoveItem(headset.Id);

Console.WriteLine($"Замовлення #{order1.Id.ToString()[..8]} | Клієнт: {order1.Customer.FullName}");
Console.WriteLine($"Кількість позицій: {order1.Items.Count} | Сума до сплати: {order1.TotalAmount:F2} грн");

// 3. Полиморфный вызов №1: оплата картой через интерфейс IPaymentMethod
IPaymentMethod paymentMethod = new CardPayment("4149499100008421");
order1.Pay(paymentMethod);
Console.WriteLine($"Новий статус замовлення #1: {order1.Status}\n");

// 4. Формирование второго заказа и оплата банковским переводом
var order2 = new Order(customer);
order2.AddItem(headset, 1);

// Полиморфный вызов №2: смена реализации IPaymentMethod
paymentMethod = new BankTransferPayment("UA213223130000026007233566001");
order2.Pay(paymentMethod);
Console.WriteLine($"Новий статус замовлення #2: {order2.Status}\n");

// 5. Проверка бизнес-правил и защиты инвариантов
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
    cancelledOrder.Pay(paymentMethod);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"[Очікувана помилка]: {ex.Message}");
}