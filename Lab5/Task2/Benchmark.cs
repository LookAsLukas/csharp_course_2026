using System.Diagnostics;

namespace Lab5.Task2;

public interface ITask
{
    void Run();
}

public interface IBenchmark
{
    double MeasureDurationInMs(ITask task, int repetitionCount);
}

public class Benchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();

        task.Run();

        Stopwatch stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < repetitionCount; i++)
        {
            task.Run();
        }
        stopwatch.Stop();

        return stopwatch.Elapsed.TotalMilliseconds / repetitionCount;
    }
}
