using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using OnlineShop.Domain.DTOs;
using OnlineShop.Domain.Services;

Console.OutputEncoding = Encoding.UTF8;

// 1. Зчитування ExternalApi:BaseUrl з appsettings.json
string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
var configuration = new ConfigurationBuilder()
    .AddJsonFile(configPath, optional: false, reloadOnChange: false)
    .Build();

string baseUrl = configuration["ExternalApi:BaseUrl"]
    ?? throw new InvalidOperationException("Параметр 'ExternalApi:BaseUrl' не налаштовано в appsettings.json.");

// 2. Один спільний екземпляр HttpClient для всіх запитів
using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

var contactsService = new ExternalContactsService(httpClient);
int[] userIds = [1, 2, 3];

// 3. Додаткове завдання: порівняння послідовного та паралельного (Task.WhenAll) завантаження
Console.WriteLine("=== 1. Порівняння послідовних та паралельних HTTP-запитів ===");
try
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

    // Послідовні запити
    var swSequential = Stopwatch.StartNew();
    var sequentialUsers = await contactsService.GetUsersSequentialAsync(userIds, cts.Token);
    swSequential.Stop();

    // Паралельні запити через Task.WhenAll
    Console.WriteLine("Loading external contacts...");
    var swConcurrent = Stopwatch.StartNew();
    List<ExternalUser> concurrentUsers = await contactsService.GetUsersConcurrentAsync(userIds, cts.Token);
    swConcurrent.Stop();

    Console.WriteLine($"Received: {concurrentUsers.Count}\n");

    // 4. Виведення довідника згідно з Варіантом 1 («Контакти покупців»)
    Console.WriteLine("=== Контакти покупців (зовнішній довідник) ===");
    foreach (var user in concurrentUsers)
    {
        Console.WriteLine($"{user.Id} | {user.Name} | {user.Email}");
    }

    Console.WriteLine($"\nЧас послідовного виконання (3 запити): {swSequential.ElapsedMilliseconds} мс");
    Console.WriteLine($"Час паралельного виконання (Task.WhenAll): {swConcurrent.ElapsedMilliseconds} мс\n");
}
catch (OperationCanceledException)
{
    Console.WriteLine("[Помилка]: Час очікування HTTP-запиту вичерпано або операцію скасовано.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"[Мережева помилка HttpRequestException]: {ex.Message}");
}
catch (JsonException ex)
{
    Console.WriteLine($"[Помилка формату JSON]: {ex.Message}");
}

// 5. Демонстрація обробки мережевої помилки (неіснуюча адреса сервера)
Console.WriteLine("=== 2. Перевірка обробки помилки мережі ===");
using var brokenClient = new HttpClient
{
    BaseAddress = new Uri("https://non-existent-domain-for-lab8-test.invalid/")
};
var brokenService = new ExternalContactsService(brokenClient);

try
{
    using var errorCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    Console.WriteLine("Спроба запиту до неіснуючого сервера...");
    await brokenService.GetUserAsync(1, errorCts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("[Очікувана помилка OperationCanceledException]: Перевищено тайм-аут очікування відповіді.");
}
catch (HttpRequestException ex)
{
    Console.WriteLine($"[Очікувана помилка HttpRequestException]: Не вдалося виконати запит ({ex.Message}).");
}
catch (JsonException ex)
{
    Console.WriteLine($"[Очікувана помилка JsonException]: Некоректний JSON ({ex.Message}).");
}

Console.WriteLine("\nЗастосунок завершив роботу штатно без аварійного падіння.");