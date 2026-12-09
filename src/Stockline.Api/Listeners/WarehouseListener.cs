public sealed class WarehouseListener : IOrderConfirmedListener
{
    public void OnConfirmed(OrderConfirmed order)
    {
        Console.WriteLine($"Warehouse: pick {order.Quantity} x {order.Sku}");
    }
}