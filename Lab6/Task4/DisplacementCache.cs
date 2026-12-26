namespace Lab6.Task4;

public interface IDisplacementCache<T>
{
    int Capacity { get; set; }
    TimeSpan Ttl { get; set; }
    ITimeService TimeService { get; }

    IReadOnlyDictionary<string, T> GetAllCacheItems();
    void AddOrUpdate(string key, T item);
    T TryGet(string key);
    void ClearExpiredItems();
}

public interface ITimeService
{
    DateTime GetNowTime();
}

public class DisplacementCache<T> : IDisplacementCache<T>
{
    private sealed class CacheEntry
    {
        public T Value { get; set; }
        public DateTime AddedAt { get; set; }
        public TimeSpan Ttl { get; set; }
        public DateTime LastAccessed { get; set; }
    }

    private readonly Dictionary<string, CacheEntry> items = new();
    private int capacity;
    private TimeSpan ttl;

    public int Capacity
    {
        get => capacity;
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            capacity = value;
            EvictIfOverCapacity();
        }
    }

    public TimeSpan Ttl
    {
        get => ttl;
        set
        {
            if (value < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }
            ttl = value;
        }
    }

    public ITimeService TimeService { get; }

    public DisplacementCache(ITimeService timeService, int capacity = 100, TimeSpan? ttl = null)
    {
        TimeService = timeService ?? throw new ArgumentNullException(nameof(timeService));
        this.capacity = capacity;
        this.ttl = ttl.GetValueOrDefault(TimeSpan.FromMinutes(30));
    }

    private DateTime Now => TimeService.GetNowTime();

    public IReadOnlyDictionary<string, T> GetAllCacheItems()
    {
        DateTime now = Now;
        var result = new Dictionary<string, T>();
        foreach (var pair in items)
        {
            if (now - pair.Value.AddedAt <= pair.Value.Ttl)
            {
                result[pair.Key] = pair.Value.Value;
            }
        }
        return result;
    }

    public void AddOrUpdate(string key, T item)
    {
        if (key == null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        DateTime now = Now;
        var entry = new CacheEntry
        {
            Value = item,
            AddedAt = now,
            Ttl = Ttl,
            LastAccessed = now
        };
        items[key] = entry;
        EvictIfOverCapacity();
    }

    public T TryGet(string key)
    {
        if (!items.TryGetValue(key, out CacheEntry entry))
        {
            return default;
        }

        DateTime now = Now;
        if (now - entry.AddedAt > entry.Ttl)
        {

            items.Remove(key);
            return default;
        }

        entry.LastAccessed = now;
        return entry.Value;
    }

    public void ClearExpiredItems()
    {
        DateTime now = Now;
        var expired = new List<string>();
        foreach (var pair in items)
        {
            if (now - pair.Value.AddedAt > pair.Value.Ttl)
            {
                expired.Add(pair.Key);
            }
        }

        foreach (string key in expired)
        {
            items.Remove(key);
        }
    }

    private void EvictIfOverCapacity()
    {
        while (items.Count > Capacity)
        {
            string oldestKey = null;
            DateTime oldestTime = DateTime.MaxValue;

            foreach (var pair in items)
            {
                if (pair.Value.LastAccessed < oldestTime)
                {
                    oldestTime = pair.Value.LastAccessed;
                    oldestKey = pair.Key;
                }
            }

            if (oldestKey == null)
            {
                break;
            }

            items.Remove(oldestKey);
        }
    }
}

public class FakeTimeService : ITimeService
{
    public DateTime Now { get; set; }

    public FakeTimeService(DateTime now)
    {
        Now = now;
    }

    public DateTime GetNowTime()
    {
        return Now;
    }
}
