using System.Collections.Generic;

namespace Marketplace.Core;

public class User
{
    public Guid Id { get; }
    public DateTime RegisterDate { get; }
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
