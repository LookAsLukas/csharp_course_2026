using System.Diagnostics;
using Lab8.Task3;

namespace Lab8.Task3Tests;

public class PaymentGatewayTests
{
    [Test]
    public async Task ProcessPaymentAsync_TenPayments_NeverExceedsThreeConcurrent()
    {
        var gateway = new PaymentGateway(100);

        await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => gateway.ProcessPaymentAsync(100m)));

        Assert.That(gateway.MaxConcurrent, Is.EqualTo(3));
    }

    [Test]
    public async Task ProcessPaymentAsync_CancelledPayment_FreesSlot()
    {
        var gateway = new PaymentGateway(200);
        using var cancellationTokenSource = new CancellationTokenSource(50);

        Assert.That(
            async () => await gateway.ProcessPaymentAsync(100m, cancellationTokenSource.Token),
            Throws.InstanceOf<OperationCanceledException>());

        var stopwatch = Stopwatch.StartNew();
        await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => gateway.ProcessPaymentAsync(100m)));
        stopwatch.Stop();

        Assert.That(stopwatch.ElapsedMilliseconds, Is.LessThan(350));
    }
}
