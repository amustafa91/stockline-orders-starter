public sealed class ReceiptListener : IOrderConfirmedListener
{
    public void OnConfirmed(OrderConfirmed order)
    {
        Console.WriteLine($"Receipt for {order.OrderId}: {order.Total} USD");
    }
}