public sealed class CheckoutDispatcher(IEnumerable<IPlaceOrderHandler> handlers)
{
    public Task<PlaceOrderResult> Send(
        PlaceOrderCommand command, CancellationToken cancellationToken)
    {
        var registered = handlers.ToArray();
        if (registered.Length != 1)
            throw new InvalidOperationException(
                $"Expected one handler, found {registered.Length}.");

        return registered[0].Execute(command, cancellationToken);
    }
}