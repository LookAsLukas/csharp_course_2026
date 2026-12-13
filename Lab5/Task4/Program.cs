namespace Lab5.Task4;

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Шаг 2. Массовое обновление цен (100 000 товаров, скидка 20%) ===");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{"Тип",-22} {"Время (мс)",-14} {"GC Gen0",-10}");
        Console.WriteLine(new string('-', 70));

        RunPriceTask(new ClassPriceUpdateTask(), "Класс (ProductClass)");
        RunPriceTask(new StructPriceUpdateTask(), "Структура (ProductStruct)");
        RunPriceTask(new RecordPriceUpdateTask(), "Рекорд (ProductRecord)");
        RunPriceTask(new RecordStructPriceUpdateTask(), "Рекорд-структура (ProductRecordStruct)");

        Console.WriteLine();
        Console.WriteLine("=== Шаг 3. Поиск в HashSet<T> (100 000 элементов, 50 000 Contains) ===");
        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{"Тип",-22} {"Время (мс)",-14} {"GC Gen0",-10}");
        Console.WriteLine(new string('-', 70));

        RunSearchTask(new ClassContainsTask(), "Класс (ProductClass)");
        RunSearchTask(new StructContainsTask(), "Структура (ProductStruct)");
        RunSearchTask(new RecordContainsTask(), "Рекорд (ProductRecord)");
        RunSearchTask(new RecordStructContainsTask(), "Рекорд-структура (ProductRecordStruct)");

        Console.WriteLine();
        Console.WriteLine("Аналитика:");
        Console.WriteLine("1. `with` создаёт копию объекта с изменённым полем (компилятор генерирует копирующий конструктор/метод клонирования).");
        Console.WriteLine("2. Классы сравниваются по ссылке (быстро), структуры и рекорды — по значению всех полей (медленнее, особенно для «тяжелых» типов).");
        Console.WriteLine("3. Массив рекорд-структур хранит значения напрямую; `with` создаёт копию структуры на стеке/в ячейке массива, не выделяя объекты в куче, поэтому GC не растёт, в отличие от массива рекордов-классов.");
    }

    private static void RunPriceTask(MeasuredTask task, string name)
    {
        task.Run();
        Console.WriteLine($"{name,-22} {task.TimeMs,-14:F2} {task.GcGen0Collections,-10}");
    }

    private static void RunSearchTask(MeasuredTask task, string name)
    {
        task.Run();
        Console.WriteLine($"{name,-22} {task.TimeMs,-14:F2} {task.GcGen0Collections,-10}");
    }
}
