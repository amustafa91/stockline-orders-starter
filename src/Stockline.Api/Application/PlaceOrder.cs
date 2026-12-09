public sealed class PlaceOrder(
    ProductCatalog catalog, OrderPricing pricing,
    OrderStore store, IPaymentGateway payments, OrderConfirmedPublisher publisher,
    CustomerCatalog customers, CustomerDiscountPolicyFactory factory) : IPlaceOrderHandler
{
    public async Task<PlaceOrderResult> Execute(
        PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Sku)
            || command.Quantity is < 1 or > 100)
            return new OrderRejected("Provide a SKU and quantity from 1 to 100.");

        var product = catalog.Find(command.Sku);
        if (product is null)
            return new OrderRejected("Unknown product SKU.");

        var customer = customers.Find(command.CustomerId ?? "standard");
        if (customer is not { IsActive: true })
            return new OrderRejected("Unknown or inactive customer.");

        var policy = factory.Select(customer.Category);
        var total = pricing.Calculate(product, command.Quantity, policy);
        var order = store.Start(product, command.Quantity, total);
        var decision = await payments.AuthorizeAsync(
            order.OperationKey, order.Total, cancellationToken);
        var saved = store.Complete(order, decision);
        if (saved.Status == "Confirmed")
            publisher.Publish(new OrderConfirmed(saved.Id, saved.Sku, saved.Quantity, saved.Total));
        return new OrderPlaced(saved);
    }
}
