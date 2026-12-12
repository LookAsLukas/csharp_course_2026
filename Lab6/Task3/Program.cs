namespace Lab6.Task3;

public static class Program
{
    public static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product(Guid.NewGuid(), "Телефон", 4.5),
            new Product(Guid.NewGuid(), "Ноутбук", 4.8),
            new Product(Guid.NewGuid(), "Наушники", 4.2),
            new Product(Guid.NewGuid(), "Чехол", 3.9)
        };

        List<Seller> sellers = new List<Seller>
        {
            new Seller(Guid.NewGuid(), "Продавец А", 4.9),
            new Seller(Guid.NewGuid(), "Продавец Б", 4.1),
            new Seller(Guid.NewGuid(), "Продавец В", 4.7)
        };

        List<Product> topProducts = RatingCatalog.GetTopRated(products, 3);
        List<Seller> topSellers = RatingCatalog.GetTopRated(sellers, 2);

        Console.WriteLine("Топ-3 товаров:");
        foreach (Product product in topProducts)
        {
            Console.WriteLine($"{product.Name} — {product.Rating}");
        }

        Console.WriteLine("Топ-2 продавцов:");
        foreach (Seller seller in topSellers)
        {
            Console.WriteLine($"{seller.Name} — {seller.Rating}");
        }
    }
}
