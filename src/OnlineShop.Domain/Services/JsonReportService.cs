using System.Text.Encodings.Web;
using System.Text.Json;
using OnlineShop.Domain.DTOs;
using OnlineShop.Domain.Entities;

namespace OnlineShop.Domain.Services;

public class JsonReportService
{
    public List<OrderReport> BuildReports(IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .Select(o => new OrderReport(
                OrderId: o.Id,
                CustomerName: o.Customer.Name,
                Total: o.TotalAmount,
                Status: o.Status.ToString(),
                ItemsCount: o.Items.Count))
            .ToList();
    }

    public async Task ExportOrdersAsync(IEnumerable<Order> orders, string filePath, bool writeIndented = true)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

        var reports = BuildReports(orders);

        var options = new JsonSerializerOptions
        {
            WriteIndented = writeIndented,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        string json = JsonSerializer.Serialize(reports, options);

        string? directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(filePath, json);
    }

    public async Task<List<OrderReport>> ImportReportsAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("Шлях до файлу не може бути порожнім.", nameof(filePath));

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл звіту не знайдено за шляхом: {filePath}", filePath);

        string json = await File.ReadAllTextAsync(filePath);

        var restored = JsonSerializer.Deserialize<List<OrderReport>>(json);
        if (restored is null)
            throw new JsonException("Не вдалося десеріалізувати звіт: отримано порожній результат (null).");

        return restored;
    }
}