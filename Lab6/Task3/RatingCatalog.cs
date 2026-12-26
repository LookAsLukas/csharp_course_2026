namespace Lab6.Task3;

public interface IRateable
{
    double Rating { get; }
}

public static class RatingCatalog
{

    public static List<T> GetTopRated<T>(IEnumerable<T> items, int count) where T : IRateable
    {
        List<T> sorted = new List<T>(items);
        sorted.Sort((x, y) => y.Rating.CompareTo(x.Rating));

        List<T> top = new List<T>();
        int limit = Math.Min(count, sorted.Count);
        for (int i = 0; i < limit; i++)
        {
            top.Add(sorted[i]);
        }
        return top;
    }
}

public class Product : IEntity, IRateable
{
    public Guid Id { get; }
    public string Name { get; set; }
    public double Rating { get; set; }

    public Product(Guid id, string name, double rating)
    {
        Id = id;
        Name = name;
        Rating = rating;
    }
}

public class Seller : IEntity, IRateable
{
    public Guid Id { get; }
    public string Name { get; set; }
    public double Rating { get; set; }

    public Seller(Guid id, string name, double rating)
    {
        Id = id;
        Name = name;
        Rating = rating;
    }
}
