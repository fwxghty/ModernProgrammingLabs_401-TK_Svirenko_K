using System.Diagnostics.CodeAnalysis;
using OnlineShop.Domain.ValueObjects;

namespace OnlineShop.Domain.Entities;

public class Customer
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public required string Email { get; init; }
    public required Address Address { get; init; }
    public string? PhoneNumber { get; init; }

    public Customer() { }

    [SetsRequiredMembers]
    public Customer(string name, string email, Address address, string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Ім'я клієнта не може бути порожнім.", nameof(name));

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Вказано некоректну електронну адресу.", nameof(email));

        ArgumentNullException.ThrowIfNull(address);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Email = email.Trim();
        Address = address;
        PhoneNumber = string.IsNullOrWhiteSpace(phoneNumber) ? null : phoneNumber.Trim();
    }
}