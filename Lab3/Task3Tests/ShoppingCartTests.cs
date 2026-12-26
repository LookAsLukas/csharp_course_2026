using Marketplace.Core;

namespace Lab3.Task3Tests;

public class ShoppingCartTests
{
    [Test]
    public void AddProduct_IndexerAndTotalPrice()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Product(1, "Ноутбук", 100000m, ProductCategory.Electronics));
        cart.AddProduct(new Product(2, "Футболка", 2000m, ProductCategory.Clothing));
        cart.AddProduct(new Product(3, "Хлеб", 50m, ProductCategory.Food));

        Assert.That(cart[0].Name, Is.EqualTo("Ноутбук"));
        Assert.That(cart[2].Name, Is.EqualTo("Хлеб"));

        decimal expected = 100000m * 0.95m + 2000m * 0.90m + 50m;
        Assert.That(cart.TotalPrice, Is.EqualTo(expected));
    }

    [Test]
    public void GetAllProducts_ReturnsCopy_ExternalChangesDoNotAffectCart()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Product(1, "Товар", 100m, ProductCategory.None));

        Product[] copy = cart.GetAllProducts();
        copy[0] = new Product(999, "Другой", 999m, ProductCategory.None);

        Assert.That(cart[0].Id, Is.EqualTo(1));
        Assert.That(cart.GetAllProducts().Length, Is.EqualTo(1));
    }

    [Test]
    public void Clear_RemovesAllProducts()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Product(1, "Товар", 100m, ProductCategory.None));
        cart.Clear();

        Assert.That(cart.GetAllProducts().Length, Is.EqualTo(0));
    }
}

public class MarketingServiceTests
{
    [Test]
    public void ApplySecretDiscount_ReducesTotalPrice()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Product(1, "Товар", 1000m, ProductCategory.None));

        MarketingService marketing = new MarketingService();
        marketing.ApplySecretDiscount(cart, 300m);

        Assert.That(cart.TotalPrice, Is.EqualTo(700m));
    }
}

public class UserTests
{
    [Test]
    public void GetUserFullName_ReturnsNameAndSurname()
    {
        User user = new User("ivanov", "hash", "Иван", "Иванов", "123", "+79001234567");
        Assert.That(user.GetUserFullName(), Is.EqualTo("Иван Иванов"));
    }
}
