using System.Collections;
using Lab7.Task4;

namespace Lab7.Task4Tests;

public class TimeSeriesStatTests
{
    [Test]
    public void ExponentialSmoothing_FirstPointEqualsOriginalY()
    {
        var data = new[] { new DataPoint(1, 10), new DataPoint(2, 20) };

        var result = data.SmoothExponentialy(0.5).ToList();

        Assert.That(result[0].ExpSmoothedY, Is.EqualTo(10));
    }

    [Test]
    public void ExponentialSmoothing_AppliesFormula()
    {

        var data = new[] { new DataPoint(1, 10), new DataPoint(2, 20) };

        var result = data.SmoothExponentialy(0.5).ToList();

        Assert.That(result[1].ExpSmoothedY, Is.EqualTo(15));
    }

    [Test]
    public void ExponentialSmoothing_IsLazy()
    {
        var source = new CountingDataEnumerable(1, 2, 3);

        var result = source.SmoothExponentialy(0.5);

        Assert.That(source.MoveCount, Is.Zero);

        _ = result.ToList();

        Assert.That(source.MoveCount, Is.EqualTo(4));
    }

    [Test]
    public void MovingAverage_WindowWidthOne_ReturnsOriginalY()
    {
        var data = new[] { new DataPoint(1, 5), new DataPoint(2, 10), new DataPoint(3, 15) };

        var result = data.MovingAverage(1).ToList();

        Assert.That(result[0].AvgSmoothedY, Is.EqualTo(5));
        Assert.That(result[1].AvgSmoothedY, Is.EqualTo(10));
        Assert.That(result[2].AvgSmoothedY, Is.EqualTo(15));
    }

    [Test]
    public void MovingAverage_ComputesWindowAverage()
    {

        var data = new[] { new DataPoint(1, 5), new DataPoint(2, 10), new DataPoint(3, 15) };

        var result = data.MovingAverage(2).ToList();

        Assert.That(result[0].AvgSmoothedY, Is.EqualTo(5));
        Assert.That(result[1].AvgSmoothedY, Is.EqualTo(7.5));
        Assert.That(result[2].AvgSmoothedY, Is.EqualTo(12.5));
    }

    [Test]
    public void MovingMax_ComputesWindowMax()
    {

        var data = new[] { new DataPoint(1, 5), new DataPoint(2, 10), new DataPoint(3, 3) };

        var result = data.MovingMax(2).ToList();

        Assert.That(result[0].MaxY, Is.EqualTo(5));
        Assert.That(result[1].MaxY, Is.EqualTo(10));
        Assert.That(result[2].MaxY, Is.EqualTo(10));
    }

    [Test]
    public void MovingAverage_InvalidWindowWidth_Throws()
    {
        var data = new[] { new DataPoint(1, 5) };

        Assert.Throws<ArgumentOutOfRangeException>(() => data.MovingAverage(0).ToList());
        Assert.Throws<ArgumentOutOfRangeException>(() => data.MovingAverage(-1).ToList());
    }

    [Test]
    public void MovingMax_InvalidWindowWidth_Throws()
    {
        var data = new[] { new DataPoint(1, 5) };

        Assert.Throws<ArgumentOutOfRangeException>(() => data.MovingMax(0).ToList());
    }

    private class CountingDataEnumerable : IEnumerable<DataPoint>
    {
        private readonly double[] ys;
        public int MoveCount { get; private set; }

        public CountingDataEnumerable(params double[] ys)
        {
            this.ys = ys;
        }

        public IEnumerator<DataPoint> GetEnumerator()
        {
            return new CountingEnumerator(this);
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private class CountingEnumerator : IEnumerator<DataPoint>
        {
            private readonly CountingDataEnumerable list;
            private int index = -1;

            public CountingEnumerator(CountingDataEnumerable list)
            {
                this.list = list;
            }

            public bool MoveNext()
            {
                list.MoveCount++;
                index++;
                return index < list.ys.Length;
            }

            public void Reset() => throw new NotSupportedException();

            public DataPoint Current => new DataPoint(index, list.ys[index]);

            object IEnumerator.Current => Current;

            public void Dispose() { }
        }
    }
}
