namespace Lab8.Task2;

public class NotificationService
{
    private readonly int _emailDelayMs;
    private readonly int _pushDelayMs;

    public NotificationService(int emailDelayMs = 800, int pushDelayMs = 500)
    {
        _emailDelayMs = emailDelayMs;
        _pushDelayMs = pushDelayMs;
    }

    public virtual async Task SendEmailAsync(string email, string message)
    {
        await Task.Delay(_emailDelayMs);
    }

    public virtual async Task SendPushAsync(string deviceId, string message)
    {
        await Task.Delay(_pushDelayMs);
    }

    public async Task NotifyCheckoutSuccessAsync(string email, string deviceId)
    {
        var emailTask = SendEmailAsync(email, "Order confirmed");
        var pushTask = SendPushAsync(deviceId, "Order confirmed");
        await Task.WhenAll(emailTask, pushTask);
    }
}
