public sealed class PaymentLoggingGateway(
    IPaymentGateway inner, ILogger<PaymentLoggingGateway> logger) : IPaymentGateway
{
    public async Task<PaymentDecision> AuthorizeAsync(
        string operationKey, decimal total, CancellationToken cancellationToken)
    {
        var decision = await inner.AuthorizeAsync(operationKey, total, cancellationToken);
        logger.LogInformation("Payment {OperationKey}: {Decision}", operationKey, decision);
        return decision;
    }
}
