using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Payments;
using OnlineShop.Domain.Services;
using OnlineShop.Domain.ValueObjects;

Console.OutputEncoding = Encoding.UTF8;

// 1. Зчитування конфігурації з appsettings.json
string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
var configuration = new ConfigurationBuilder()
    .AddJsonFile(configPath, optional: false, reloadOnChange: false)
    .Build();

string relativeFilePath = configuration["Storage:FilePath"]
    ?? throw new InvalidOperationException("Параметр 'Storage:FilePath' не налаштовано в appsettings.json.");

bool writeIndented = bool.TryParse(configuration["Storage:WriteIndented"], out bool parsedIndented)
    ? parsedIndented
    : true;

string reportFilePath = Path.Combine(AppContext.BaseDirectory, relativeFilePath);

// 2. Підготовка тестових даних (6 замовлень)
var customers = new[]
{
    new Customer { Name = "Свіренко Кирило", Email = "k.svirenko@nupp.edu.ua", Address = new Address("Полтава", "Соборності", "42", "36000") },
    new Customer { Name = "Коваленко Олександр", Email = "o.kovalenko@gmail.com", Address = new Address("Київ", "Хрещатик", "10", "01001") },
    new Customer { Name = "Мельник Ірина", Email = "i.melnyk@ukr.net", Address = new Address("Львів", "Свободи", "15", "79000") }
};

var laptop = new Product("Ноутбук ASUS Vivobook S 15 OLED", 34999.00m);
var mouse = new Product("Миша Logitech G Pro X Superlight 2", 5499.00m);
var headset = new Product("Гарнітура Razer BlackShark V2 X", 1899.00m);
var monitor = new Product("Монітор 27\" 2K 180Hz IPS", 11499.00m);

var cardPayment = new CardPayment("4149499100008421");
var orders = new List<Order>();

var o1 = new Order(customers[0]); o1.AddItem(laptop, 1); o1.AddItem(mouse, 1); o1.Pay(cardPayment);
var o2 = new Order(customers[1]); o2.AddItem(monitor, 2); o2.Pay(cardPayment);
var o3 = new Order(customers[2]); o3.AddItem(headset, 3);
var o4 = new Order(customers[0]); o4.AddItem(mouse, 2); o4.Pay(cardPayment);
var o5 = new Order(customers[1]); o5.AddItem(laptop, 1); o5.Cancel();
var o6 = new Order(customers[2]); o6.AddItem(monitor, 1); o6.AddItem(headset, 1); o6.Pay(cardPayment);

orders.AddRange([o1, o2, o3, o4, o5, o6]);

var reportService = new JsonReportService();

// 3. Експорт у JSON-файл
Console.WriteLine("=== 1. Експорт звіту про замовлення у JSON ===");
Console.WriteLine($"Шлях збереження (з конфігурації): {reportFilePath}");
Console.WriteLine($"Форматування WriteIndented: {writeIndented}\n");

try
{
    await reportService.ExportOrdersAsync(orders, reportFilePath, writeIndented);
    Console.WriteLine("Звіт успішно збережено у JSON-файл!\n");
}
catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
{
    Console.WriteLine($"Помилка запису файлу: {ex.Message}");
    return;
}

// 4. Читання та десеріалізація JSON-файлу
Console.WriteLine("=== 2. Зчитування та десеріалізація звіту з JSON ===");
try
{
    var restoredReports = await reportService.ImportReportsAsync(reportFilePath);

    foreach (var r in restoredReports)
    {
        Console.WriteLine($"Замовлення #{r.OrderId.ToString()[..8]} | Клієнт: {r.CustomerName,-20} | " +
                          $"Позицій: {r.ItemsCount} | Статус: {r.Status,-9} | Сума: {r.Total:F2} грн");
    }

    int totalOrdersCount = restoredReports.Count;
    decimal totalReportSum = restoredReports.Sum(r => r.Total);

    Console.WriteLine(new string('-', 85));
    Console.WriteLine($"Підсумок зі звіту -> Кількість замовлень: {totalOrdersCount} | Загальна сума: {totalReportSum:F2} грн\n");
}
catch (Exception ex) when (ex is FileNotFoundException or JsonException or IOException)
{
    Console.WriteLine($"Помилка читання звіту: {ex.Message}");
}

// 5. Обробка помилок: відсутній файл та некоректний JSON
Console.WriteLine("=== 3. Перевірка обробки помилок файлів та JSON ===");

// А) Відсутній файл
string missingFilePath = Path.Combine(AppContext.BaseDirectory, "data", "non-existent-report.json");
try
{
    Console.WriteLine("Спроба прочитати відсутній файл...");
    await reportService.ImportReportsAsync(missingFilePath);
}
catch (FileNotFoundException ex)
{
    Console.WriteLine($"[Очікувана помилка FileNotFoundException]: {ex.Message}\n");
}

// Б) Пошкоджений JSON
string corruptedFilePath = Path.Combine(AppContext.BaseDirectory, "data", "corrupted.json");
try
{
    Console.WriteLine("Спроба прочитати пошкоджений JSON-файл...");
    await File.WriteAllTextAsync(corruptedFilePath, "{ invalid_json: [123, ");
    await reportService.ImportReportsAsync(corruptedFilePath);
}
catch (JsonException ex)
{
    Console.WriteLine($"[Очікувана помилка JsonException]: {ex.Message}");
}
finally
{
    if (File.Exists(corruptedFilePath))
        File.Delete(corruptedFilePath);
}