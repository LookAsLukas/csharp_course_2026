namespace Lab5.Task1;

public static class ChartDataGenerator
{
    private static readonly Random Random = new();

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
        var results = new List<ExperimentResult>();

        for (var i = 0; i < repetitions; i++)
        {
            var fieldsCount = Random.NextInclusive(16, 512);
            var averageTime = Random.NextDoubleInclusive(1, 100);

            results.Add(new ExperimentResult(fieldsCount, averageTime));
        }

        return results;
    }
}
