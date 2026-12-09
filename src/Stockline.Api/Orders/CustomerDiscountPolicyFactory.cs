public sealed class CustomerDiscountPolicyFactory
{
    public IDiscountPolicy Select(CustomerCategory category) => category switch
    {
        CustomerCategory.Standard => new NoCustomerDiscount(),
        CustomerCategory.Trade => new TradeCustomerDiscount(),
        _ => throw new ArgumentOutOfRangeException(nameof(category))
    };
}