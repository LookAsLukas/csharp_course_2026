namespace Lab7.Task3;

public static class ExtensionsTask
{

    public static double Median(this IEnumerable<double> items)
    {
        var sorted = items.OrderBy(x => x).ToList();

        if (sorted.Count == 0)
        {
            throw new InvalidOperationException("Последовательность не содержит элементов.");
        }

        int mid = sorted.Count / 2;

        if (sorted.Count % 2 == 1)
        {
            return sorted[mid];
        }

        return (sorted[mid - 1] + sorted[mid]) / 2.0;
    }

    public static IEnumerable<(T First, T Second)> Bigrams<T>(this IEnumerable<T> items)
    {
        using var enumerator = items.GetEnumerator();

        if (!enumerator.MoveNext())
        {
            yield break;
        }

        T previous = enumerator.Current;

        while (enumerator.MoveNext())
        {
            T current = enumerator.Current;
            yield return (previous, current);
            previous = current;
        }
    }
}
