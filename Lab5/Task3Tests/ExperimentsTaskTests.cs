using Lab5.Task3;

namespace Lab5.Task3Tests;

class StubBenchmark : IBenchmark
{
    public double MeasureDurationInMs(ITask task, int repetitionCount)
    {
        task.Run();
        return 1.0;
    }
}

public class ExperimentsTaskTests
{
    [Test]
    public void BuildChartDataForArrayCreation_ReturnsPointsForAllFieldCounts()
    {
        ChartData data = ExperimentsTask.BuildChartDataForArrayCreation(new StubBenchmark(), 1);

        Assert.That(data.Title, Is.EqualTo("Create array"));
        Assert.That(data.ClassPoints.Count, Is.EqualTo(Constants.FieldCounts.Count));
        Assert.That(data.StructPoints.Count, Is.EqualTo(Constants.FieldCounts.Count));

        int expected = 16;
        foreach (ExperimentResult point in data.ClassPoints)
        {
            Assert.That(point.FieldsCount, Is.EqualTo(expected));
            expected *= 2;
        }
    }

    [Test]
    public void BuildChartDataForMethodCall_ReturnsPointsForAllFieldCounts()
    {
        ChartData data = ExperimentsTask.BuildChartDataForMethodCall(new StubBenchmark(), 1);

        Assert.That(data.Title, Is.EqualTo("Call method with argument"));
        Assert.That(data.ClassPoints.Count, Is.EqualTo(Constants.FieldCounts.Count));
        Assert.That(data.StructPoints.Count, Is.EqualTo(Constants.FieldCounts.Count));
    }
}
