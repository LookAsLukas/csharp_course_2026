using Lab6.Task4;

namespace Lab6.Task4Tests;

public class DisplacementCacheTests
{
    [Test]
    public void AddOrUpdateAndTryGet_Basic()
    {
        var time = new FakeTimeService(new DateTime(2026, 1, 1));
        var cache = new DisplacementCache<string>(time, capacity: 10, ttl: TimeSpan.FromMinutes(30));

        cache.AddOrUpdate("a", "value-a");

        Assert.That(cache.TryGet("a"), Is.EqualTo("value-a"));
        Assert.That(cache.TryGet("missing"), Is.Null);
    }

    [Test]
    public void Capacity_Exceeds_LruEvicted()
    {
        var time = new FakeTimeService(new DateTime(2026, 1, 1));
        var cache = new DisplacementCache<string>(time, capacity: 2, ttl: TimeSpan.FromMinutes(30));

        cache.AddOrUpdate("a", "a");
        time.Now = time.Now.AddSeconds(1);
        cache.AddOrUpdate("b", "b");
        time.Now = time.Now.AddSeconds(1);

        _ = cache.TryGet("a");
        time.Now = time.Now.AddSeconds(1);

        cache.AddOrUpdate("c", "c");

        IReadOnlyDictionary<string, string> all = cache.GetAllCacheItems();
        Assert.That(all.ContainsKey("a"), Is.True);
        Assert.That(all.ContainsKey("c"), Is.True);
        Assert.That(all.ContainsKey("b"), Is.False);
    }

    [Test]
    public void Capacity_Reduced_EvictsExcess()
    {
        var time = new FakeTimeService(new DateTime(2026, 1, 1));
        var cache = new DisplacementCache<string>(time, capacity: 5, ttl: TimeSpan.FromMinutes(30));

        cache.AddOrUpdate("a", "a");
        cache.AddOrUpdate("b", "b");
        cache.AddOrUpdate("c", "c");

        cache.Capacity = 2;

        Assert.That(cache.GetAllCacheItems().Count, Is.EqualTo(2));
    }

    [Test]
    public void Ttl_ExpiredItem_IsNotReturned()
    {
        var time = new FakeTimeService(new DateTime(2026, 1, 1, 10, 0, 0));
        var cache = new DisplacementCache<string>(time, capacity: 10, ttl: TimeSpan.FromMinutes(30));

        cache.AddOrUpdate("a", "a");

        time.Now = new DateTime(2026, 1, 1, 10, 40, 0);

        Assert.That(cache.TryGet("a"), Is.Null);
    }

    [Test]
    public void ClearExpiredItems_RemovesExpired()
    {
        var time = new FakeTimeService(new DateTime(2026, 1, 1, 10, 0, 0));
        var cache = new DisplacementCache<string>(time, capacity: 10, ttl: TimeSpan.FromMinutes(30));

        cache.AddOrUpdate("a", "a");
        cache.AddOrUpdate("b", "b");

        time.Now = new DateTime(2026, 1, 1, 10, 40, 0);

        cache.ClearExpiredItems();

        Assert.That(cache.GetAllCacheItems().Count, Is.EqualTo(0));
    }

    [Test]
    public void Ttl_Changed_AffectsOnlyNewItems()
    {
        var time = new FakeTimeService(new DateTime(2026, 1, 1, 10, 0, 0));
        var cache = new DisplacementCache<string>(time, capacity: 10, ttl: TimeSpan.FromMinutes(30));

        cache.AddOrUpdate("old", "old");
        cache.Ttl = TimeSpan.FromMinutes(1);
        cache.AddOrUpdate("new", "new");

        time.Now = new DateTime(2026, 1, 1, 10, 2, 0);

        Assert.That(cache.TryGet("old"), Is.EqualTo("old"));
        Assert.That(cache.TryGet("new"), Is.Null);
    }
}
