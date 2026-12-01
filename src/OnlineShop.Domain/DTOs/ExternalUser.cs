namespace OnlineShop.Domain.DTOs;

public sealed record ExternalUser(
    int Id,
    string Name,
    string Email
);