using Lab5.Task4;

namespace Lab5.Task4Tests;

public class ProductTypesTests
{
    [Test]
    public void Record_With_CreatesCopyWithNewPrice()
    {
        ProductRecord original = new ProductRecord
        {
            Id = Guid.NewGuid(),
            Name = "Товар",
            Price = 1000m,
            Description = "Описание",
            Sku = "SKU1",
            Stock = 5,
            Created = DateTime.Now
        };

        ProductRecord updated = original with { Price = 800m };

        Assert.That(updated.Price, Is.EqualTo(800m));
        Assert.That(updated.Name, Is.EqualTo(original.Name));
        Assert.That(original.Price, Is.EqualTo(1000m));
    }

    [Test]
    public void RecordStruct_With_CreatesCopyWithNewPrice()
    {
        ProductRecordStruct original = new ProductRecordStruct
        {
            Id = Guid.NewGuid(),
            Name = "Товар",
            Price = 1000m,
            Description = "Описание",
            Sku = "SKU1",
            Stock = 5,
            Created = DateTime.Now
        };

        ProductRecordStruct updated = original with { Price = 800m };

        Assert.That(updated.Price, Is.EqualTo(800m));
        Assert.That(original.Price, Is.EqualTo(1000m));
    }

    [Test]
    public void HashSet_Contains_FindsEqualItems_ForAllTypes()
    {
        ProductRecord record = new ProductRecord
        {
            Id = Guid.NewGuid(), Name = "Товар", Price = 100m, Description = "D", Sku = "S", Stock = 1, Created = DateTime.Now
        };
        ProductRecordStruct recordStruct = new ProductRecordStruct
        {
            Id = Guid.NewGuid(), Name = "Товар", Price = 100m, Description = "D", Sku = "S", Stock = 1, Created = DateTime.Now
        };

        HashSet<ProductRecord> recordSet = new() { record };
        HashSet<ProductRecordStruct> recordStructSet = new() { recordStruct };

        Assert.That(recordSet.Contains(record with { }), Is.True);
        Assert.That(recordStructSet.Contains(recordStruct with { }), Is.True);
    }
}
