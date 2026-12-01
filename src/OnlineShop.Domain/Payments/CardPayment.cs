using OnlineShop.Domain.Interfaces;

namespace OnlineShop.Domain.Payments;

public class CardPayment : IPaymentMethod
{
    public string CardNumberMasked { get; }
    public string MethodName => $"Банківська картка ({CardNumberMasked})";

    public CardPayment(string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length < 4)
            throw new ArgumentException("Некоректний номер картки.", nameof(cardNumber));

        CardNumberMasked = $"**** **** **** {cardNumber[^4..]}";
    }

    public void Pay(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума оплати повинна перевищувати 0.");

        Console.WriteLine($"[CardPayment] Авторизація транзакції на суму {amount:F2} грн через {CardNumberMasked} успішна.");
    }
}