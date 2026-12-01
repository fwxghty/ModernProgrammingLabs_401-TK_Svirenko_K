namespace OnlineShop.Domain.Interfaces;

public interface IPaymentMethod
{
    string MethodName { get; }
    void Pay(decimal amount);
}