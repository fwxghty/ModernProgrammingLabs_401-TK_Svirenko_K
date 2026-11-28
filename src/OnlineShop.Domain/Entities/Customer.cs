namespace OnlineShop.Domain.Entities;

public class Customer
{
    public Guid Id { get; }
    public string FullName { get; private set; }
    public string Email { get; private set; }

    public Customer(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("ПІБ клієнта не може бути порожнім.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Вказано некоректну електронну адресу.", nameof(email));

        Id = Guid.NewGuid();
        FullName = fullName.Trim();
        Email = email.Trim();
    }
}