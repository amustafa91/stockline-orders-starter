public enum CustomerCategory { Standard, Trade }

public sealed record Customer(string CustomerId, CustomerCategory Category, bool IsActive);

public sealed class CustomerCatalog
{
    private readonly Customer[] _customers =
    [
        new("standard", CustomerCategory.Standard, true),
        new("trade", CustomerCategory.Trade, true),
        new("inactive", CustomerCategory.Trade, false)
    ];

    public Customer? Find(string customerId) =>
        _customers.FirstOrDefault(customer => customer.CustomerId == customerId);
}