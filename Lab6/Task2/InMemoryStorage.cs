namespace Lab6.Task2;

public interface IEntity
{
    Guid Id { get; }
}

public class InMemoryStorage<T> where T : IEntity
{
    private readonly Dictionary<Guid, T> items = new();

    public void Add(T entity)
    {
        if (entity == null)
        {
            throw new ArgumentNullException(nameof(entity));
        }
        items[entity.Id] = entity;
    }

    public T? GetById(Guid id)
    {
        return items.TryGetValue(id, out T entity) ? entity : default;
    }

    public IReadOnlyCollection<T> GetAll()
    {
        return new List<T>(items.Values);
    }
}

public class Product : IEntity
{
    public Guid Id { get; }
    public string Name { get; set; }

    public Product(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}

public class Seller : IEntity
{
    public Guid Id { get; }
    public string Name { get; set; }

    public Seller(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}
