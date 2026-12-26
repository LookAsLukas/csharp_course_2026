using System.Collections;
using Lab7.Task1;

namespace Lab7.Task1Tests;

public class ZipSumTests
{
    [Test]
    public void ZipSum_ReturnsPairwiseSums()
    {
        int[] first = { 1, 2, 3 };
        int[] second = { 10, 20, 30 };

        var result = EnumerableExtensions.ZipSum(first, second);

        Assert.That(result, Is.EqualTo(new[] { 11, 22, 33 }));
    }

    [Test]
    public void ZipSum_EmptySequences_ReturnsEmpty()
    {
        var result = EnumerableExtensions.ZipSum(Array.Empty<int>(), Array.Empty<int>());

        Assert.That(result, Is.Empty);
    }

    [Test]
    public void ZipSum_IsLazy_ElementsComputedOnEnumeration()
    {
        var first = new LazyList<int>(1, 2, 3);
        var second = new LazyList<int>(4, 5, 6);

        var result = EnumerableExtensions.ZipSum(first, second);

        Assert.That(first.MoveCount, Is.Zero);

        var list = result.ToList();

        Assert.That(list, Is.EqualTo(new[] { 5, 7, 9 }));

        Assert.That(first.MoveCount, Is.EqualTo(4));
    }

    private class LazyList<T> : IEnumerable<T>
    {
        private readonly T[] items;
        public int MoveCount { get; private set; }

        public LazyList(params T[] items)
        {
            this.items = items;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new LazyEnumerator(this);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private class LazyEnumerator : IEnumerator<T>
        {
            private readonly LazyList<T> list;
            private int index = -1;

            public LazyEnumerator(LazyList<T> list)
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
