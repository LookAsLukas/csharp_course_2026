using System.Text;

using Lab5.Task2;

namespace Lab5.Task2Tests;

public class BenchmarkTests
{
    private const int StringLength = 10000;
    private static string? sink;

    private class StringBuilderTask : ITask
    {
        public void Run()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < StringLength; i++)
            {
                sb.Append('a');
            }
            sink = sb.ToString();
        }
    }

    private class StringConstructorTask : ITask
    {
        public void Run()
        {
            sink = new string('a', StringLength);
        }
    }

    [Test]
    public void StringConstructorFasterThanStringBuilder()
    {

        int repetitions = 10000;
        Benchmark benchmark = new Benchmark();

        double constructorTime = benchmark.MeasureDurationInMs(new StringConstructorTask(), repetitions);
        double builderTime = benchmark.MeasureDurationInMs(new StringBuilderTask(), repetitions);

        Console.WriteLine($"String constructor: {constructorTime:F4} ms; StringBuilder: {builderTime:F4} ms");

        Assert.Less(constructorTime, builderTime);
    }
}
