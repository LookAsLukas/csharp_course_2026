using System.Collections;
using Lab7.Task2;

namespace Lab7.Task2Tests;

public class CustomLinqExtensionsTests
{
    [Test]
    public void MyWhere_FiltersByPredicate()
    {
        int[] source = { 1, 2, 3, 4, 5, 6 };

        var result = source.MyWhere(x => x % 2 == 0);

        Assert.That(result, Is.EqualTo(new[] { 2, 4, 6 }));
    }

    [Test]
    public void MySelect_TransformsElements()
    {
        int[] source = { 1, 2, 3 };

        var result = source.MySelect(x => x * 10);

        Assert.That(result, Is.EqualTo(new[] { 10, 20, 30 }));
    }

    [Test]
    public void MyWhereAndMySelect_AreLazy()
    {
        var source = new CountingEnumerable(1, 2, 3, 4, 5);

        var result = source.MyWhere(x => x > 2).MySelect(x => x * 100);

        Assert.That(source.MoveCount, Is.Zero);

        var list = result.ToList();

        Assert.That(list, Is.EqualTo(new[] { 300, 400, 500 }));

        Assert.That(source.MoveCount, Is.EqualTo(6));
    }

    [Test]
    public void MyWhere_EmptySource_ReturnsEmpty()
    {
        var result = Enumerable.Empty<int>().MyWhere(x => true);

        Assert.That(result, Is.Empty);
    }

    private class CountingEnumerable : IEnumerable<int>
    {
        private readonly int[] items;
        public int MoveCount { get; private set; }

        public CountingEnumerable(params int[] items)
        {
            this.items = items;
        }

        public IEnumerator<int> GetEnumerator()
        {
            return new CountingEnumerator(this);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private class CountingEnumerator : IEnumerator<int>
        {
            private readonly CountingEnumerable list;
            private int index = -1;

            public CountingEnumerator(CountingEnumerable list)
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

            public int Current => list.items[index];

            object IEnumerator.Current => Current;

            public void Dispose() { }
        }
    }
}
