namespace Lab8.Task3;

public sealed class ConcurrencyMeter
{
    private int _current;
    private int _max;
    private readonly object _maxLock = new object();

    public int Max
    {
        get
        {
            lock (_maxLock)
            {
                return _max;
            }
        }
    }

    public void Enter()
    {
        var now = Interlocked.Increment(ref _current);
        lock (_maxLock)
        {
            if (now > _max)
            {
                _max = now;
            }
        }
    }

    public void Exit()
    {
        Interlocked.Decrement(ref _current);
    }
}
