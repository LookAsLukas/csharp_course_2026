using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Lab5.Task4;

public interface ITask
{
    void Run();
}

public abstract class MeasuredTask : ITask
{
    public double TimeMs { get; private set; }
    public int GcGen0Collections { get; private set; }

    public void Run()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();

        int gcBefore = GC.CollectionCount(0);
        Stopwatch stopwatch = Stopwatch.StartNew();
        RunCore();
        stopwatch.Stop();

        TimeMs = stopwatch.Elapsed.TotalMilliseconds;
        GcGen0Collections = GC.CollectionCount(0) - gcBefore;
    }

    protected abstract void RunCore();
}

public static class BenchmarkData
{
    public const int Count = 100_000;

    public static ProductClass[] Classes = new ProductClass[Count];
    public static ProductStruct[] Structs = new ProductStruct[Count];
    public static ProductRecord[] Records = new ProductRecord[Count];
    public static ProductRecordStruct[] RecordStructs = new ProductRecordStruct[Count];

    static BenchmarkData()
    {
        for (int i = 0; i < Count; i++)
        {
            Guid id = Guid.NewGuid();
            string name = $"Product {i}";
            ProductClass cls = new ProductClass { Id = id, Name = name, Price = 1000m, Description = "Desc", Sku = "SKU" + i, Stock = i, Created = DateTime.Now };
            ProductStruct st = new ProductStruct { Id = id, Name = name, Price = 1000m, Description = "Desc", Sku = "SKU" + i, Stock = i, Created = DateTime.Now };
            ProductRecord rec = new ProductRecord { Id = id, Name = name, Price = 1000m, Description = "Desc", Sku = "SKU" + i, Stock = i, Created = DateTime.Now };
            ProductRecordStruct recSt = new ProductRecordStruct { Id = id, Name = name, Price = 1000m, Description = "Desc", Sku = "SKU" + i, Stock = i, Created = DateTime.Now };

            Classes[i] = cls;
            Structs[i] = st;
            Records[i] = rec;
            RecordStructs[i] = recSt;
        }
    }
}

public class ClassPriceUpdateTask : MeasuredTask
{
    protected override void RunCore()
    {
        for (int i = 0; i < BenchmarkData.Classes.Length; i++)
        {
            BenchmarkData.Classes[i].Price = BenchmarkData.Classes[i].Price * 0.8m;
        }
    }
}

public class StructPriceUpdateTask : MeasuredTask
{
    protected override void RunCore()
    {
        for (int i = 0; i < BenchmarkData.Structs.Length; i++)
        {
            ProductStruct item = BenchmarkData.Structs[i];
            BenchmarkData.Structs[i] = item with { Price = item.Price * 0.8m };
        }
    }
}

public class RecordPriceUpdateTask : MeasuredTask
{
    protected override void RunCore()
    {
        for (int i = 0; i < BenchmarkData.Records.Length; i++)
        {
            BenchmarkData.Records[i] = BenchmarkData.Records[i] with { Price = BenchmarkData.Records[i].Price * 0.8m };
        }
    }
}

public class RecordStructPriceUpdateTask : MeasuredTask
{
    protected override void RunCore()
    {
        for (int i = 0; i < BenchmarkData.RecordStructs.Length; i++)
        {
            BenchmarkData.RecordStructs[i] = BenchmarkData.RecordStructs[i] with { Price = BenchmarkData.RecordStructs[i].Price * 0.8m };
        }
    }
}

public class ClassContainsTask : MeasuredTask
{
    protected override void RunCore()
    {
        HashSet<ProductClass> set = new(BenchmarkData.Classes);
        Random random = new(42);
        for (int i = 0; i < 50_000; i++)
        {
            ProductClass item = BenchmarkData.Classes[random.Next(BenchmarkData.Classes.Length)];
            _ = set.Contains(item);
        }
    }
}

public class StructContainsTask : MeasuredTask
{
    protected override void RunCore()
    {
        HashSet<ProductStruct> set = new(BenchmarkData.Structs);
        Random random = new(42);
        for (int i = 0; i < 50_000; i++)
        {
            ProductStruct item = BenchmarkData.Structs[random.Next(BenchmarkData.Structs.Length)];
            _ = set.Contains(item);
        }
    }
}

public class RecordContainsTask : MeasuredTask
{
    protected override void RunCore()
    {
        HashSet<ProductRecord> set = new(BenchmarkData.Records);
        Random random = new(42);
        for (int i = 0; i < 50_000; i++)
        {
            ProductRecord item = BenchmarkData.Records[random.Next(BenchmarkData.Records.Length)];
            _ = set.Contains(item with { });
        }
    }
}

public class RecordStructContainsTask : MeasuredTask
{
    protected override void RunCore()
    {
        HashSet<ProductRecordStruct> set = new(BenchmarkData.RecordStructs);
        Random random = new(42);
        for (int i = 0; i < 50_000; i++)
        {
            ProductRecordStruct item = BenchmarkData.RecordStructs[random.Next(BenchmarkData.RecordStructs.Length)];
            _ = set.Contains(item with { });
        }
    }
}
