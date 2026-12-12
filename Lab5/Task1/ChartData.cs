namespace Lab5.Task1;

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
