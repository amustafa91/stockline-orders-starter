using Microsoft.Extensions.Logging;

internal static class PaymentLoggingChecks
{
    public static async Task Run(Action<bool, string> check)
    {
        const string operationKey = "authorize:preview-check";
        const decimal amount = 63.75m;
        using var cancellation = new CancellationTokenSource();
        var token = cancellation.Token;

        foreach (var decision in Enum.GetValues<PaymentDecision>())
        {
            var inner = new PendingGateway();
            var logger = new RecordingLogger();
            var gateway = new PaymentLoggingGateway(inner, logger);

            var authorization = gateway.AuthorizeAsync(operationKey, amount, token);
            check(!authorization.IsCompleted && logger.Entries.Count == 0,
                $"Waits for the inner gateway before logging {decision}");

            inner.Completion.SetResult(decision);
            check(await authorization == decision, $"Returns {decision} unchanged");
            check(inner.Calls.SequenceEqual([(operationKey, amount, token)]),
                $"Delegates the key, amount and token exactly once for {decision}");
            check(logger.Entries.SequenceEqual([(LogLevel.Information, $"Payment {operationKey}: {decision}")]),
                $"Logs {decision} once at Information");
        }

        var failingInner = new PendingGateway();
        var failureLogger = new RecordingLogger();
        var failed = new PaymentLoggingGateway(failingInner, failureLogger)
            .AuthorizeAsync(operationKey, amount, token);
        var failure = new InvalidOperationException("Gateway failed");
        failingInner.Completion.SetException(failure);
        try
        {
            await failed;
            throw new Exception("Expected the gateway failure");
        }
        catch (InvalidOperationException error)
        {
            check(ReferenceEquals(error, failure), "Propagates the original gateway error");
        }
        check(failingInner.Calls.SequenceEqual([(operationKey, amount, token)])
            && failureLogger.Entries.Count == 0, "Delegates once and logs no decision on a gateway error");

        var cancelingInner = new PendingGateway();
        var cancellationLogger = new RecordingLogger();
        var canceled = new PaymentLoggingGateway(cancelingInner, cancellationLogger)
            .AuthorizeAsync(operationKey, amount, token);
        cancellation.Cancel();
        cancelingInner.Completion.SetCanceled(token);
        try
        {
            await canceled;
            throw new Exception("Expected gateway cancellation");
        }
        catch (OperationCanceledException error)
        {
            check(canceled.IsCanceled && error.CancellationToken == token,
                "Propagates gateway cancellation with the caller token");
        }
        check(cancelingInner.Calls.SequenceEqual([(operationKey, amount, token)])
            && cancellationLogger.Entries.Count == 0, "Delegates once and logs no decision on cancellation");
    }

    private sealed class PendingGateway : IPaymentGateway
    {
        public List<(string Key, decimal Amount, CancellationToken Token)> Calls { get; } = [];
        public TaskCompletionSource<PaymentDecision> Completion { get; } = new();

        public Task<PaymentDecision> AuthorizeAsync(
            string operationKey, decimal total, CancellationToken cancellationToken)
        {
            Calls.Add((operationKey, total, cancellationToken));
            return Completion.Task;
        }
    }

    private sealed class RecordingLogger : ILogger<PaymentLoggingGateway>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state,
            Exception? exception, Func<TState, Exception?, string> formatter)
        {
            Entries.Add((logLevel, formatter(state, exception)));
        }
    }
}
