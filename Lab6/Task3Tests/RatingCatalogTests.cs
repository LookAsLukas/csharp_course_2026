using Lab6.Task3;

namespace Lab6.Task3Tests;

public class RatingCatalogTests
{
    [Test]
    public void GetTopRated_ReturnsTopNOrderedByRatingDescending()
    {
        List<Product> products = new List<Product>
        {
            new Product(Guid.NewGuid(), "А", 4.5),
            new Product(Guid.NewGuid(), "Б", 4.8),
            new Product(Guid.NewGuid(), "В", 4.2)
        };

        List<Product> top = RatingCatalog.GetTopRated(products, 2);

        Assert.That(top.Count, Is.EqualTo(2));
        Assert.That(top[0].Name, Is.EqualTo("Б"));
        Assert.That(top[1].Name, Is.EqualTo("А"));
    }

    [Test]
    public void GetTopRated_CountGreaterThanItems_ReturnsAllSorted()
    {
        List<Seller> sellers = new List<Seller>
        {
            new Seller(Guid.NewGuid(), "А", 4.1),
            new Seller(Guid.NewGuid(), "Б", 4.9)
        };

        List<Seller> top = RatingCatalog.GetTopRated(sellers, 10);

        Assert.That(top.Count, Is.EqualTo(2));
        Assert.That(top[0].Name, Is.EqualTo("Б"));
    }

    [Test]
    public void GetTopRated_Empty_ReturnsEmpty()
    {
        List<Product> products = new List<Product>();
        List<Product> top = RatingCatalog.GetTopRated(products, 3);
        Assert.That(top.Count, Is.EqualTo(0));
    }
}
