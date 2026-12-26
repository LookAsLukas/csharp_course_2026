using System.Collections.Generic;

namespace Lab7.Task4;

public static class MovingAverageTask
{

    public static IEnumerable<DataPoint> MovingAverage(this IEnumerable<DataPoint> data, int windowWidth)
    {
        if (windowWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(windowWidth), "Размер окна должен быть положительным.");
        }

        var window = new Queue<double>();
        double sum = 0;

        foreach (DataPoint point in data)
        {
            window.Enqueue(point.OriginalY);
            sum += point.OriginalY;

            if (window.Count > windowWidth)
            {
                sum -= window.Dequeue();
            }

            double average = sum / window.Count;
            yield return point.WithAvgSmoothedY(average);
        }
    }
}
