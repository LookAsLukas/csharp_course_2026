using Lab6.Task2;

namespace Lab6.Task2Tests;

public class InMemoryStorageTests
{
    [Test]
    public void AddAndGetById_ReturnsAddedEntity()
    {
        InMemoryStorage<Product> storage = new InMemoryStorage<Product>();
        Product product = new Product(Guid.NewGuid(), "Телефон");

        storage.Add(product);

        Product? found = storage.GetById(product.Id);
        Assert.That(found, Is.SameAs(product));
    }

    [Test]
    public void GetById_UnknownId_ReturnsNull()
    {
        InMemoryStorage<Product> storage = new InMemoryStorage<Product>();
        Product? found = storage.GetById(Guid.NewGuid());
        Assert.That(found, Is.Null);
    }

    [Test]
    public void GetAll_ReturnsAllEntities()
    {
        InMemoryStorage<Product> storage = new InMemoryStorage<Product>();
        storage.Add(new Product(Guid.NewGuid(), "А"));
        storage.Add(new Product(Guid.NewGuid(), "Б"));

        IReadOnlyCollection<Product> all = storage.GetAll();
        Assert.That(all.Count, Is.EqualTo(2));
    }

    [Test]
    public void GetAll_ReturnsCopy_ExternalChangesDoNotAffectStorage()
    {
        InMemoryStorage<Product> storage = new InMemoryStorage<Product>();
        storage.Add(new Product(Guid.NewGuid(), "А"));

        List<Product> copy = new List<Product>(storage.GetAll());
        copy.Clear();

        Assert.That(storage.GetAll().Count, Is.EqualTo(1));
    }
}
