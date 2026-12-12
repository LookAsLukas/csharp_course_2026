using System.Collections;

using Lab7.Task3;

namespace Lab7.Task3Tests;

public class ExtensionsTaskTests
{
    [Test]
    public void Median_OddCount_ReturnsMiddleElement()
    {
        double[] items = { 5, 1, 3 };

        double median = items.Median();

        Assert.That(median, Is.EqualTo(3));
    }

    [Test]
    public void Median_EvenCount_ReturnsAverageOfTwoMiddle()
    {
        double[] items = { 4, 1, 3, 2 };

        double median = items.Median();

        Assert.That(median, Is.EqualTo(2.5));
    }

    [Test]
    public void Median_SingleElement_ReturnsThatElement()
    {
        double[] items = { 7 };

        double median = items.Median();

        Assert.That(median, Is.EqualTo(7));
    }

    [Test]
    public void Median_EmptySequence_ThrowsInvalidOperationException()
    {
        Assert.Throws<InvalidOperationException>(() => Enumerable.Empty<double>().Median());
    }

    [Test]
    public void Bigrams_ReturnsAdjacentPairs()
    {
        int[] items = { 1, 2, 3 };

        var bigrams = items.Bigrams().ToList();

        Assert.That(bigrams, Is.EqualTo(new[] { (1, 2), (2, 3) }));
    }

    [Test]
    public void Bigrams_SingleElement_ReturnsEmpty()
    {
        var bigrams = new[] { 5 }.Bigrams();

        Assert.That(bigrams, Is.Empty);
    }

    [Test]
    public void Bigrams_EmptySequence_ReturnsEmpty()
    {
        var bigrams = Enumerable.Empty<int>().Bigrams();

        Assert.That(bigrams, Is.Empty);
    }

    [Test]
    public void Bigrams_IsLazy()
    {
        var source = new CountingEnumerable<int>(1, 2, 3, 4);

        var bigrams = source.Bigrams();

        Assert.That(source.MoveCount, Is.Zero);

        _ = bigrams.ToList();

        Assert.That(source.MoveCount, Is.EqualTo(5));
    }

    private class CountingEnumerable<T> : IEnumerable<T>
    {
        private readonly T[] items;
        public int MoveCount { get; private set; }

        public CountingEnumerable(params T[] items)
        {
            this.items = items;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new CountingEnumerator(this);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private class CountingEnumerator : IEnumerator<T>
        {
            private readonly CountingEnumerable<T> list;
            private int index = -1;

            public CountingEnumerator(CountingEnumerable<T> list)
            {
                this.list = list;
            }

            public bool MoveNext()
            {
                list.MoveCount++;
                index++;
                return index < list.items.Length;
            }

            public void Reset() => throw new NotSupportedException();

            public T Current => list.items[index];

            object IEnumerator.Current => Current;

            public void Dispose() { }
        }
    }
}
