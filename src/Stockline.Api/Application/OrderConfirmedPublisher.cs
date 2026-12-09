public sealed class OrderConfirmedPublisher(IEnumerable<IOrderConfirmedListener> listeners)
{
    public void Publish(OrderConfirmed order)
    {
        foreach (var listener in listeners)
        {
            try
            {
                listener.OnConfirmed(order);
            }
            catch (Exception error)
            {
                Console.WriteLine($"{listener.GetType().Name} failed: {error.Message}");
            }
        }
    }
}