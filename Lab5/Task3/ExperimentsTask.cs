namespace Experiments;

public class Experiments
{
    public static ChartData BuildChartDataForArrayCreation(
        IBenchmark benchmark, int repetitionsCount)
    {
        return new ChartData
        {
            Title = "Create array",
            ClassPoints = Measure(benchmark, repetitionsCount, size => new ClassArrayCreationTask(size)),
            StructPoints = Measure(benchmark, repetitionsCount, size => new StructArrayCreationTask(size))
        };
    }

    public static ChartData BuildChartDataForMethodCall(
        IBenchmark benchmark, int repetitionsCount)
    {
        return new ChartData
        {
            Title = "Call method with argument",
            ClassPoints = Measure(benchmark, repetitionsCount, size => new MethodCallWithClassArgumentTask(size)),
            StructPoints = Measure(benchmark, repetitionsCount, size => new MethodCallWithStructArgumentTask(size))
        };
    }

    private static List<ExperimentResult> Measure(IBenchmark benchmark, int repetitionsCount, Func<int, ITask> taskFactory)
    {
        List<ExperimentResult> results = [];
        foreach (var fieldCount in Constants.FieldCounts)
        {
            var task = taskFactory(fieldCount);
            var averageTime = benchmark.MeasureDurationInMs(task, repetitionsCount);
            results.Add(new ExperimentResult(fieldCount, averageTime));
        }

        return results;
    }
}
