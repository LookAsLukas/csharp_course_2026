namespace Lab7.Task1;

public static class EnumerableExtensions
{

    public static IEnumerable<int> ZipSum(IEnumerable<int> first, IEnumerable<int> second)
    {
        using var e1 = first.GetEnumerator();
        using var e2 = second.GetEnumerator();

        while (e1.MoveNext() && e2.MoveNext())
        {
            yield return e1.Current + e2.Current;
        }
    }
}
