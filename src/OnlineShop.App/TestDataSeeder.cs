using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Payments;
using OnlineShop.Domain.Repositories;
using OnlineShop.Domain.ValueObjects;

namespace OnlineShop.App;

public static class TestDataSeeder
{
    public static void Seed(
        InMemoryRepository<Customer> customerRepo,
        InMemoryRepository<Product> productRepo,
        InMemoryRepository<Order> orderRepo)
    {
        var customers = new List<Customer>
        {
            new() { Name = "Свіренко Кирило", Email = "k.svirenko@nupp.edu.ua", Address = new Address("Полтава", "Соборності", "42", "36000"), PhoneNumber = "+380501112233" },
            new() { Name = "Коваленко Олександр", Email = "o.kovalenko@gmail.com", Address = new Address("Київ", "Хрещатик", "10", "01001") },
            new() { Name = "Мельник Ірина", Email = "i.melnyk@ukr.net", Address = new Address("Львів", "Свободи", "15", "79000"), PhoneNumber = "+380672223344" },
            new() { Name = "Бондаренко Дмитро", Email = "d.bondarenko@gmail.com", Address = new Address("Харків", "Сумська", "25", "61000") },
            new() { Name = "Ткаченко Анна", Email = "a.tkachenko@gmail.com", Address = new Address("Дніпро", "Яворницького", "50", "49000"), PhoneNumber = "+380933334455" }
        };

        foreach (var c in customers)
            customerRepo.Add(c);

        var products = new List<Product>
        {
            new("Ноутбук ASUS Vivobook S 15 OLED", 34999.00m),
            new("Миша Logitech G Pro X Superlight 2", 5499.00m),
            new("Гарнітура Razer BlackShark V2 X", 1899.00m),
            new("Монітор 27\" 2K 180Hz IPS", 11499.00m),
            new("Клавіатура механічна Keychron K2", 3899.00m),
            new("Килимок для миші XL", 450.00m),
            new("Кабель USB-C 2m", 320.00m),
            new("SSD Samsung 980 1TB NVMe", 3299.00m)
        };

        foreach (var p in products)
            productRepo.Add(p);

        var random = new Random(42);
        var cardPayment = new CardPayment("4149499100008421");

        // Створюємо 20 тестових замовлень
        for (int i = 0; i < 20; i++)
        {
            var customer = customers[i % customers.Count];
            var order = new Order(customer);

            int itemsCount = random.Next(1, 4);
            for (int j = 0; j < itemsCount; j++)
            {
                var product = products[random.Next(products.Count)];
                int qty = random.Next(1, 4);
                order.AddItem(product, qty);
            }

            // Частину замовлень оплачуємо, частину залишаємо створеними або скасованими
            if (i % 4 != 3)
            {
                order.Pay(cardPayment);
            }
            else if (i == 19)
            {
                order.Cancel();
            }

            orderRepo.Add(order);
        }
    }
}