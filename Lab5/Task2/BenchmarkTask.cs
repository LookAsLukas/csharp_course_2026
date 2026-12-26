using System.Diagnostics;
using System.Text;
using NUnit.Framework;

namespace Experiments;

public class Benchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();

        task.Run();

        var stopwatch = Stopwatch.StartNew();
        for (var i = 0; i < repetitionCount; i++)
        {
            task.Run();
        }

        stopwatch.Stop();

        return stopwatch.Elapsed.TotalMilliseconds / repetitionCount;
    }
}

[TestFixture]
public class RealBenchmarkUsageSample
{
    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {
        var repetitionsCount = 10000;
        var benchmark = new Benchmark();

        var stringBuilderTask = new StringBuilderTask();
        var stringConstructorTask = new StringConstructorTask();

        var stringBuilderTime = benchmark.MeasureDurationInMs(stringBuilderTask, repetitionsCount);
        var stringConstructorTime = benchmark.MeasureDurationInMs(stringConstructorTask, repetitionsCount);

        Assert.Less(stringConstructorTime, stringBuilderTime);
    }

    private class StringBuilderTask : ITask
    {
        public void Run()
        {
            var stringBuilder = new StringBuilder();
            for (var i = 0; i < 10000; i++)
            {
                stringBuilder.Append('a');
            }

            stringBuilder.ToString();
        }
    }

    private class StringConstructorTask : ITask
    {
        public void Run()
        {
            new string('a', 10000);
        }
    }
}
