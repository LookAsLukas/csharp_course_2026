namespace Lab8.Task3;

public sealed class PaymentGateway
{
    private readonly SemaphoreSlim _throttler = new SemaphoreSlim(3, 3);
    private readonly ConcurrencyMeter _meter = new ConcurrencyMeter();
    private readonly int _processingMs;

    public PaymentGateway(int processingMs = 1000)
    {
        _processingMs = processingMs;
    }

    public int MaxConcurrent => _meter.Max;

    public async Task ProcessPaymentAsync(decimal amount, CancellationToken cancellationToken = default)
    {
        await _throttler.WaitAsync(cancellationToken);
        try
        {
            _meter.Enter();
            await Task.Delay(_processingMs, cancellationToken);
        }
        finally
        {
            _meter.Exit();
            _throttler.Release();
        }
    }
}
