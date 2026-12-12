using System.Collections.Generic;

namespace Lab7.Task4;

public static class MovingMaxTask
{

    public static IEnumerable<DataPoint> MovingMax(this IEnumerable<DataPoint> data, int windowWidth)
    {
        if (windowWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(windowWidth), "Размер окна должен быть положительным.");
        }

        var window = new Queue<double>();

        foreach (DataPoint point in data)
        {
            window.Enqueue(point.OriginalY);

            if (window.Count > windowWidth)
            {
                window.Dequeue();
            }

            double max = window.Peek();
            foreach (double value in window)
            {
                if (value > max)
                {
                    max = value;
                }
            }

            yield return point.WithMaxY(max);
        }
    }
}
