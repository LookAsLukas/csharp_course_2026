using Lab5.Task1;

namespace Lab5.Task1Tests;

public class RandomExtensionsTests
{
    [Test]
    public void NextInclusive_ReturnsValueInRangeIncludingMax()
    {
        Random random = new Random(42);
        const int min = 10;
        const int max = 20;

        for (int i = 0; i < 1000; i++)
        {
            int value = random.NextInclusive(min, max);
            Assert.That(value, Is.GreaterThanOrEqualTo(min));
            Assert.That(value, Is.LessThanOrEqualTo(max));
        }

        bool sawMax = false;
        for (int i = 0; i < 100000; i++)
        {
            if (random.NextInclusive(min, max) == max)
            {
                sawMax = true;
                break;
            }
        }
        Assert.That(sawMax, Is.True);
    }

    [Test]
    public void NextDoubleInclusive_ReturnsValueInRange()
    {
        Random random = new Random(42);
        const double min = 1.5;
        const double max = 2.5;

        for (int i = 0; i < 1000; i++)
        {
            double value = random.NextDoubleInclusive(min, max);
            Assert.That(value, Is.GreaterThanOrEqualTo(min));
            Assert.That(value, Is.LessThanOrEqualTo(max));
        }
    }
}

public class ChartDataGeneratorTests
{
    [Test]
    public void GenerateRandomChartData_ProducesRandomData()
    {
        ChartData data = ChartDataGenerator.GenerateRandomChartData(100);

        Assert.That(data.Title, Is.EqualTo("Random"));
        Assert.That(data.StructPoints.Count, Is.EqualTo(100));
        Assert.That(data.ClassPoints.Count, Is.EqualTo(100));

        foreach (ExperimentResult point in data.StructPoints)
        {
            Assert.That(point.FieldsCount, Is.GreaterThanOrEqualTo(16));
            Assert.That(point.FieldsCount, Is.LessThanOrEqualTo(512));
            Assert.That(point.AverageTime, Is.GreaterThanOrEqualTo(1.0));
            Assert.That(point.AverageTime, Is.LessThanOrEqualTo(100.0));
        }
    }
}
