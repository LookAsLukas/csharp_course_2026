namespace Lab7.Task4;

public static class ExpSmoothingTask
{

    public static IEnumerable<DataPoint> SmoothExponentialy(this IEnumerable<DataPoint> data, double alpha)
    {
        double? previous = null;

        foreach (DataPoint point in data)
        {
            double smoothed;
            if (previous is null)
            {
                smoothed = point.OriginalY;
            }
            else
            {
                smoothed = alpha * point.OriginalY + (1.0 - alpha) * previous.Value;
            }

            previous = smoothed;
            yield return point.WithExpSmoothedY(smoothed);
        }
    }
}
