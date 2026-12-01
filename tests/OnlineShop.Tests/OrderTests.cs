using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Interfaces;
using OnlineShop.Domain.Services;
using OnlineShop.Domain.ValueObjects;

namespace OnlineShop.Tests;

public class OrderTests
{
    private static Customer CreateTestCustomer() => new()
    {
        Name = "Свіренко Кирило",
        Email = "k.svirenko@nupp.edu.ua",
        Address = new Address("Полтава", "Соборності", "42", "36000")
    };

    // 1. Успішний сценарій: правильний підрахунок суми замовлення з двома товарами
    [Fact]
    public void TotalAmount_WithTwoDifferentProducts_ReturnsCorrectSum()
    {
        // Arrange
        var customer = CreateTestCustomer();
        var order = new Order(customer);
        var laptop = new Product("Ноутбук ASUS", 35000m);
        var mouse = new Product("Миша Logitech", 2500m);

        // Act
        order.AddItem(laptop, 1);
        order.AddItem(mouse, 2);

        // Assert
        Assert.Equal(2, order.Items.Count);
        Assert.Equal(40000m, order.TotalAmount);
    }

    // 2. Помилковий сценарій ([Theory]): AddItem із кількістю 0 або -1 викликає виняток і не змінює замовлення
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_WithZeroOrNegativeQuantity_ThrowsArgumentOutOfRangeException_AndLeavesOrderUnchanged(int invalidQuantity)
    {
        // Arrange
        var order = new Order(CreateTestCustomer());
        var product = new Product("Гарнітура Razer", 1800m);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => order.AddItem(product, invalidQuantity));
        Assert.Empty(order.Items);
        Assert.Equal(0m, order.TotalAmount);
        Assert.Equal(OrderStatus.Created, order.Status);
    }

    // 3. Успішний сценарій: перехід Order зі стану Created до Paid
    [Fact]
    public void Pay_WhenOrderIsCreatedAndHasItems_TransitionsStatusToPaid()
    {
        // Arrange
        var order = new Order(CreateTestCustomer());
        order.AddItem(new Product("Монітор 2K", 11500m), 1);
        var fakePayment = new FakePaymentMethod(shouldSucceed: true);

        // Act
        order.Pay(fakePayment);

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(1, fakePayment.CallsCount);
        Assert.Equal(11500m, fakePayment.LastChargedAmount);
    }

    // 4. Помилковий сценарій: заборона повторної оплати без зміни статусу
    [Fact]
    public void Pay_WhenOrderIsAlreadyPaid_ThrowsInvalidOperationException_AndKeepsStatusPaid()
    {
        // Arrange
        var order = new Order(CreateTestCustomer());
        order.AddItem(new Product("Клавіатура", 3200m), 1);
        var fakePayment = new FakePaymentMethod(shouldSucceed: true);
        order.Pay(fakePayment);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => order.Pay(fakePayment));
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(1, fakePayment.CallsCount);
    }

    // 5а. Перевірка події: OrderPaid виникає після успішної оплати та викликає двох підписників (додаткове завдання)
    [Fact]
    public void ProcessPayment_WhenSuccessful_RaisesOrderPaidEventForTwoSubscribers()
    {
        // Arrange
        var logs = new List<string>();
        var service = new OrderProcessingService(msg => logs.Add(msg));

        int firstSubscriberCalls = 0;
        int secondSubscriberCalls = 0;
        Order? receivedOrder = null;

        service.OrderPaid += (_, paidOrder) =>
        {
            firstSubscriberCalls++;
            receivedOrder = paidOrder;
        };
        service.OrderPaid += (_, _) => secondSubscriberCalls++;

        var order = new Order(CreateTestCustomer());
        order.AddItem(new Product("SSD 1TB", 3300m), 1);
        var fakePayment = new FakePaymentMethod(shouldSucceed: true);

        // Act
        service.ProcessPayment(order, fakePayment);

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.Equal(1, firstSubscriberCalls);
        Assert.Equal(1, secondSubscriberCalls);
        Assert.Same(order, receivedOrder);
    }

    // 5б. Перевірка події: OrderPaid НЕ виникає при помилці оплати, стан залишається Created
    [Fact]
    public void ProcessPayment_WhenPaymentFails_DoesNotRaiseOrderPaidEvent_AndKeepsStatusCreated()
    {
        // Arrange
        var service = new OrderProcessingService(_ => { });
        int eventCallsCount = 0;
        service.OrderPaid += (_, _) => eventCallsCount++;

        var order = new Order(CreateTestCustomer());
        order.AddItem(new Product("SSD 1TB", 3300m), 1);
        var failingFakePayment = new FakePaymentMethod(shouldSucceed: false);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => service.ProcessPayment(order, failingFakePayment));
        Assert.Equal(OrderStatus.Created, order.Status);
        Assert.Equal(0, eventCallsCount);
    }

    // Fake-реалізація IPaymentMethod для ізольованого тестування
    private sealed class FakePaymentMethod : IPaymentMethod
    {
        private readonly bool _shouldSucceed;

        public string MethodName => "Fake Payment Method";
        public int CallsCount { get; private set; }
        public decimal LastChargedAmount { get; private set; }

        public FakePaymentMethod(bool shouldSucceed)
        {
            _shouldSucceed = shouldSucceed;
        }

        public void Pay(decimal amount)
        {
            CallsCount++;
            LastChargedAmount = amount;

            if (!_shouldSucceed)
            {
                throw new InvalidOperationException("Тестовий збій платіжного шлюзу.");
            }
        }
    }
}