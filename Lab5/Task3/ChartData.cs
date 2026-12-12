namespace Lab5.Task3;

public class ChartData
{
    public string Title { get; set; }
    public IList<ExperimentResult> StructPoints { get; set; }
    public IList<ExperimentResult> ClassPoints { get; set; }
}

public class ExperimentResult
{
    public int FieldsCount { get; set; }
    public double AverageTime { get; set; }

    public ExperimentResult(int fieldsCount, double averageTime)
    {
        FieldsCount = fieldsCount;
        AverageTime = averageTime;
    }
}

public static class Constants
{
    public const int ArraySize = 10000;
    public static IReadOnlyCollection<int> FieldCounts { get; }

    static Constants()
    {
        var fc = new List<int>();
        for (var i = 16; i <= 512; i *= 2)
        {
            fc.Add(i);
        }
        FieldCounts = fc.AsReadOnly();
    }
}
