using System.Security.Cryptography;
using System.Text;

namespace Lab3.Task2;

public class User
{
    public Guid Id { get; init; }
    public DateTime RegisterDate { get; init; }

    public string Login { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Inn { get; set; }
    public string PasswordHash { get; set; }

    private string phone;

    public string Phone
    {
        get => phone;
        set
        {
            if (!IsPhoneValid(value))
            {
                throw new ArgumentException("Некорректный номер телефона.");
            }
            phone = value;
        }
    }

    public User()
    {
        Id = Guid.NewGuid();
        RegisterDate = DateTime.Now;
    }

    public User(string login, string passwordHash, string name, string surname, string inn, string phone)
        : this()
    {
        Login = login;
        PasswordHash = passwordHash;
        Name = name;
        Surname = surname;
        Inn = inn;
        Phone = phone;
    }

    public string GetUserFullName()
    {
        return Name + " " + Surname;
    }

    private bool TryUpdatePhone(string phone)
    {
        if (IsPhoneValid(phone))
        {
            Phone = phone;
            return true;
        }
        return false;
    }

    private static bool IsPhoneValid(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return false;
        }

        foreach (char c in phone)
        {
            if (!char.IsDigit(c) && c != '+' && c != '-' && c != '(' && c != ')' && c != ' ')
            {
                return false;
            }
        }

        return phone.Length >= 5 && phone.Length <= 20;
    }
}

public static class UserCreator
{
    public static User CreateUser(string login, string password, string name, string surname, string inn, string phone)
    {
        string passwordHash = ComputeMd5Hash(password);
        return new User(login, passwordHash, name, surname, inn, phone);
    }

    private static string ComputeMd5Hash(string password)
    {
        byte[] hashBytes = MD5.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(hashBytes);
    }
}
