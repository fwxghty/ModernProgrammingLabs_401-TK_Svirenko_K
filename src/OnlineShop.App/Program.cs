using System.Text;
using OnlineShop.App;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Repositories;

Console.OutputEncoding = Encoding.UTF8;

var customerRepo = new InMemoryRepository<Customer>();
var productRepo = new InMemoryRepository<Product>();
var orderRepo = new InMemoryRepository<Order>();

TestDataSeeder.Seed(customerRepo, productRepo, orderRepo);

var orders = orderRepo.GetAll();
var customers = customerRepo.GetAll();

Console.WriteLine($"Всього клієнтів: {customers.Count} | Всього замовлень: {orders.Count}\n");

// 1. Усі orders з Total > 1000
var ordersOver1000 = orders
    .Where(o => o.TotalAmount > 1000m)
    .ToList();
Console.WriteLine($"1. Замовлень із сумою > 1000 грн: {ordersOver1000.Count}");

// 2. Топ-5 найдорожчих orders
var top5Orders = orders
    .OrderByDescending(o => o.TotalAmount)
    .Take(5)
    .ToList();
Console.WriteLine("\n2. Топ-5 найдорожчих замовлень:");
foreach (var o in top5Orders)
    Console.WriteLine($"   #{o.Id.ToString()[..8]} — {o.TotalAmount:F2} грн (Клієнт: {o.Customer.Name})");

// 3. Загальна сума продажів
var totalSales = orders.Sum(o => o.TotalAmount);
Console.WriteLine($"\n3. Загальна сума продажів: {totalSales:F2} грн");

// 4. Середня вартість order
var averageOrderValue = orders.Average(o => o.TotalAmount);
Console.WriteLine($"4. Середня вартість замовлення: {averageOrderValue:F2} грн");

// 5. Кількість orders кожного customer через GroupBy
var ordersPerCustomer = orders
    .GroupBy(o => o.Customer)
    .Select(g => new { CustomerName = g.Key.Name, OrdersCount = g.Count() })
    .ToList();
Console.WriteLine("\n5. Кількість замовлень кожного клієнта:");
foreach (var item in ordersPerCustomer)
    Console.WriteLine($"   {item.CustomerName}: {item.OrdersCount} зам.");

// 6. Усі products з усіх orders через SelectMany
var allOrderedProducts = orders
    .SelectMany(o => o.Items)
    .Select(i => i.Product)
    .Distinct()
    .ToList();
Console.WriteLine($"\n6. Унікальних товарів у всіх замовленнях (SelectMany): {allOrderedProducts.Count}");
foreach (var p in allOrderedProducts)
    Console.WriteLine($"   - {p.Name}");

// 7. Топ-3 products за проданою quantity
var top3ProductsByQty = orders
    .SelectMany(o => o.Items)
    .GroupBy(i => i.Product.Name)
    .Select(g => new { ProductName = g.Key, TotalQuantity = g.Sum(i => i.Quantity) })
    .OrderByDescending(x => x.TotalQuantity)
    .Take(3)
    .ToList();
Console.WriteLine("\n7. Топ-3 товари за проданою кількістю:");
foreach (var item in top3ProductsByQty)
    Console.WriteLine($"   {item.ProductName} — {item.TotalQuantity} шт.");

// 8. Customers, які витратили більше 5000
var bigSpenders = orders
    .GroupBy(o => o.Customer)
    .Where(g => g.Sum(o => o.TotalAmount) > 5000m)
    .Select(g => new { g.Key.Name, TotalSpent = g.Sum(o => o.TotalAmount) })
    .ToList();
Console.WriteLine("\n8. Клієнти, які витратили більше 5000 грн:");
foreach (var c in bigSpenders)
    Console.WriteLine($"   {c.Name}: {c.TotalSpent:F2} грн");

// 9. Перевірити через Any, чи існує order > 10000
bool hasOrderOver10000 = orders.Any(o => o.TotalAmount > 10000m);
Console.WriteLine($"\n9. Чи існує замовлення > 10000 грн: {hasOrderOver10000}");

// 10. Створити Dictionary<Guid, decimal> із загальними витратами customer
Dictionary<Guid, decimal> customerSpendingDict = orders
    .GroupBy(o => o.Customer.Id)
    .ToDictionary(g => g.Key, g => g.Sum(o => o.TotalAmount));

Console.WriteLine("\n10. Словник витрат (CustomerId -> TotalSpent):");
foreach (var kvp in customerSpendingDict)
{
    var name = customers.First(c => c.Id == kvp.Key).Name;
    Console.WriteLine($"   {kvp.Key.ToString()[..8]}... ({name}) -> {kvp.Value:F2} грн");
}