namespace Experiments;

public static class ChartDataGenerator
{
    private static readonly Random random = new Random();

    public static ChartData GenerateArrayCreationChartData(int repetitions)
    {
        return Experiments.BuildChartDataForArrayCreation(new Benchmark(), repetitions);
    }

    public static ChartData GenerateMethodCallChartData(int repetitions)
    {
        return Experiments.BuildChartDataForMethodCall(new Benchmark(), repetitions);
    }

    public static ChartData GenerateRandomChartData(int repetitions)
    {
        var chartData = new ChartData
        {
            Title = "Random",
            StructPoints = GenerateExperimentResults(repetitions),
            ClassPoints = GenerateExperimentResults(repetitions)
        };
        return chartData;
    }

    private static List<ExperimentResult> GenerateExperimentResults(int repetitions)
    {
        List<ExperimentResult> results = [];

        for (var i = 0; i < repetitions; i++)
        {
            var fieldsCount = random.NextInclusive(16, 512);
            var averageTime = random.NextDoubleInclusive(1, 100);

            results.Add(new ExperimentResult(fieldsCount, averageTime));
        }

        return results;
    }
}
