public sealed class NoCustomerDiscount : IDiscountPolicy
{
    public DiscountOffer? GetOffer(Product product, int quantity) => null;
}

public sealed class TradeCustomerDiscount : IDiscountPolicy
{
    public DiscountOffer? GetOffer(Product product, int quantity) =>
        quantity >= 10 ? new("trade-customer", 0.20m) : null;
}