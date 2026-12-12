namespace Lab5.Task3;

public class ExperimentsTask
{
    public static ChartData BuildChartDataForArrayCreation(IBenchmark benchmark, int repetitionsCount)
    {
        var classesTimes = Measure(benchmark, size => new ClassArrayCreationTask(size), repetitionsCount);
        var structuresTimes = Measure(benchmark, size => new StructArrayCreationTask(size), repetitionsCount);

        return new ChartData
        {
            Title = "Create array",
            ClassPoints = classesTimes,
            StructPoints = structuresTimes,
        };
    }

    public static ChartData BuildChartDataForMethodCall(IBenchmark benchmark, int repetitionsCount)
    {
        var classesTimes = Measure(benchmark, size => new MethodCallWithClassArgumentTask(size), repetitionsCount);
        var structuresTimes = Measure(benchmark, size => new MethodCallWithStructArgumentTask(size), repetitionsCount);

        return new ChartData
        {
            Title = "Call method with argument",
            ClassPoints = classesTimes,
            StructPoints = structuresTimes,
        };
    }

    private static List<ExperimentResult> Measure(IBenchmark benchmark, Func<int, ITask> taskFactory, int repetitionsCount)
    {
        var results = new List<ExperimentResult>();

        foreach (int fieldCount in Constants.FieldCounts)
        {
            ITask task = taskFactory(fieldCount);
            double averageTime = benchmark.MeasureDurationInMs(task, repetitionsCount);
            results.Add(new ExperimentResult(fieldCount, averageTime));
        }

        return results;
    }
}
