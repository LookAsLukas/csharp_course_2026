using System.Collections.Generic;

namespace Marketplace.Core;

public class ShoppingCart
{
    private readonly List<Product> products = new();
    private decimal discount;

    private static decimal GetCategoryDiscountRate(ProductCategory category)
    {
        if (category.HasFlag(ProductCategory.Clothing))
        {
            return 0.10m;
        }
        if (category.HasFlag(ProductCategory.Electronics))
        {
            return 0.05m;
        }
        return 0m;
    }

    public Product this[int index] => products[index];

    public decimal TotalPrice
    {
        get
        {
            decimal sum = 0m;
            foreach (Product product in products)
            {
                decimal rate = GetCategoryDiscountRate(product.Categories);
                sum += product.Price * (1m - rate);
            }
            return sum - discount < 0m ? 0m : sum - discount;
        }
    }

    public void AddProduct(Product product)
    {
        if (product == null)
        {
            throw new ArgumentNullException(nameof(product));
        }
        products.Add(product);
    }

    public void Clear()
    {
        products.Clear();
    }

    public Product[] GetAllProducts()
    {
        Product[] copy = new Product[products.Count];
        for (int i = 0; i < products.Count; i++)
        {
            copy[i] = products[i];
        }
        return copy;
    }

    internal void SetDiscount(decimal amount)
    {
        if (amount < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }
        discount = amount;
    }
}
