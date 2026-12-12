namespace Lab6.Task2;

public static class Program
{
    public static void Main()
    {
        InMemoryStorage<Product> storage = new InMemoryStorage<Product>();

        Product phone = new Product(Guid.NewGuid(), "Телефон");
        Product book = new Product(Guid.NewGuid(), "Книга");

        storage.Add(phone);
        storage.Add(book);

        Product? found = storage.GetById(phone.Id);
        Console.WriteLine(found != null ? found.Name : "Не найден");

        Product? missing = storage.GetById(Guid.NewGuid());
        Console.WriteLine(missing != null ? missing.Name : "Не найден (и это нормально)");

        foreach (Product product in storage.GetAll())
        {
            Console.WriteLine(product.Name);
        }

    }
}
