using OnlineShop.Domain.Interfaces;

namespace OnlineShop.Domain.Payments;

public class BankTransferPayment : IPaymentMethod
{
    public string Iban { get; }
    public string MethodName => $"Банківський переказ IBAN ({Iban})";

    public BankTransferPayment(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
            throw new ArgumentException("IBAN рахунку не може бути порожнім.", nameof(iban));

        Iban = iban.Trim().ToUpperInvariant();
    }

    public void Pay(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Сума переказу повинна перевищувати 0.");

        Console.WriteLine($"[BankTransferPayment] Сформовано платіжне доручення на суму {amount:F2} грн на рахунок {Iban}.");
    }
}