namespace OnlineShop.Domain.Services;

public static class DiscountPolicies
{
    public static readonly Func<decimal, decimal> NoDiscount = total => total;
    public static readonly Func<decimal, decimal> TenPercentDiscount = total => total * 0.90m;
    public static readonly Func<decimal, decimal> TwentyPercentDiscount = total => total * 0.80m;
}