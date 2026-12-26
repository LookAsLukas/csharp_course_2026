using System.Collections.Concurrent;
using System.Diagnostics;
using Lab8.Task2;

namespace Lab8.Task2Tests;

public class NotificationServiceTests
{
    [Test]
    public async Task NotifyCheckoutSuccessAsync_SendsEmailAndPushConcurrently()
    {
        var events = new ConcurrentQueue<string>();
        var service = new TestNotificationService(events, 200, 200);

        await service.NotifyCheckoutSuccessAsync("user@example.com", "device-1");

        var eventList = events.ToList();
        var firstFinishIndex = Math.Min(eventList.IndexOf("email:finish"), eventList.IndexOf("push:finish"));
        var lastStartIndex = Math.Max(eventList.IndexOf("email:start"), eventList.IndexOf("push:start"));

        Assert.That(lastStartIndex, Is.LessThan(firstFinishIndex));
    }

    [Test]
    public async Task NotifyCheckoutSuccessAsync_TakesLessThanSumOfDelays()
    {
        var service = new NotificationService(300, 300);
        var stopwatch = Stopwatch.StartNew();

        await service.NotifyCheckoutSuccessAsync("user@example.com", "device-1");

        stopwatch.Stop();

        Assert.That(stopwatch.ElapsedMilliseconds, Is.LessThan(500));
    }

    private sealed class TestNotificationService : NotificationService
    {
        private readonly ConcurrentQueue<string> _events;

        public TestNotificationService(ConcurrentQueue<string> events, int emailDelayMs, int pushDelayMs)
            : base(emailDelayMs, pushDelayMs)
        {
            _events = events;
        }

        public override async Task SendEmailAsync(string email, string message)
        {
            _events.Enqueue("email:start");
            await base.SendEmailAsync(email, message);
            _events.Enqueue("email:finish");
        }

        public override async Task SendPushAsync(string deviceId, string message)
        {
            _events.Enqueue("push:start");
            await base.SendPushAsync(deviceId, message);
            _events.Enqueue("push:finish");
        }
    }
}
