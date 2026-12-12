namespace Lab5.Task4;

public class ProductClass
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public string Sku { get; set; }
    public int Stock { get; set; }
    public DateTime Created { get; set; }
}

public struct ProductStruct
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Description { get; set; }
    public string Sku { get; set; }
    public int Stock { get; set; }
    public DateTime Created { get; set; }
}

public record ProductRecord
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Price { get; set; }
    public string Description { get; init; }
    public string Sku { get; init; }
    public int Stock { get; init; }
    public DateTime Created { get; init; }
}

public record struct ProductRecordStruct
{
    public Guid Id { get; init; }
    public string Name { get; init; }
    public decimal Price { get; set; }
    public string Description { get; init; }
    public string Sku { get; init; }
    public int Stock { get; init; }
    public DateTime Created { get; init; }
}
