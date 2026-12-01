namespace OnlineShop.Domain.ValueObjects;

public record Address(
    string City,
    string Street,
    string Building,
    string PostalCode
);