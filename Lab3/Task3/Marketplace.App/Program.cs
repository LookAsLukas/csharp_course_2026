using Marketplace.Core;

namespace Marketplace.App;

public static class Program
{
    public static void Main()
    {
        ShoppingCart cart = new ShoppingCart();
        cart.AddProduct(new Product(1, "Ноутбук", 100000m, ProductCategory.Electronics));
        cart.AddProduct(new Product(2, "Футболка", 2000m, ProductCategory.Clothing));
        cart.AddProduct(new Product(3, "Хлеб", 50m, ProductCategory.Food));

        Console.WriteLine("Товаров в корзине: " + cart.GetAllProducts().Length);
        Console.WriteLine("По индексу 1: " + cart[1].Name);
        Console.WriteLine("Итоговая сумма: " + cart.TotalPrice);

        MarketingService marketing = new MarketingService();
        marketing.ApplySecretDiscount(cart, 5000m);
        Console.WriteLine("С учетом секретной скидки: " + cart.TotalPrice);

        cart.Clear();
        Console.WriteLine("После очистки: " + cart.GetAllProducts().Length);

    }
}
