namespace Lab3.Task2;

public static class Program
{
    public static void Main()
    {
        User user = new User
        {
            Login = "ivanov",
            Name = "Иван",
            Surname = "Иванов",
            Inn = "1234567890",
            Phone = "+79001234567"
        };

        Console.WriteLine(user.GetUserFullName());

        user.Phone = "+79009998877";
        Console.WriteLine(user.Phone);

        User created = UserCreator.CreateUser("petrova", "pass456", "Анна", "Петрова", "0987654321", "89001234567");
        Console.WriteLine(created.GetUserFullName());
        Console.WriteLine(created.PasswordHash);
    }
}
