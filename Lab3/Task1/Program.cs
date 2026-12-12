namespace Lab3.Task1;

public static class Program
{
    public static void Main()
    {
        User user1 = new User("ivanov", "qwerty123", "Иван", "Иванов", "1234567890", "+79001234567");
        User user2 = new User("petrova", "pass456", "Анна", "Петрова", "0987654321", "89001234567");

        Console.WriteLine(user1.GetUserFullName());
        Console.WriteLine(user2.GetUserFullName());

        bool updated = user1.TryUpdatePhone("+79009998877");
        Console.WriteLine(updated ? "Телефон изменен" : "Телефон не изменен");

        bool invalid = user1.TryUpdatePhone("abc");
        Console.WriteLine(invalid ? "Телефон изменен" : "Телефон не изменен");
    }
}
