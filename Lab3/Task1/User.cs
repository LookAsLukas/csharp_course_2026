namespace Lab3.Task1;

public class User
{
    public readonly Guid id;
    public readonly DateTime registerDate;

    public string login;
    public string password;
    public string name;
    public string surname;
    public string inn;
    public string phone;

    public User(string login, string password, string name, string surname, string inn, string phone)
    {
        id = Guid.NewGuid();
        registerDate = DateTime.Now;

        this.login = login;
        this.password = password;
        this.name = name;
        this.surname = surname;
        this.inn = inn;
        this.phone = phone;
    }

    public string GetUserFullName()
    {
        return name + " " + surname;
    }

    public bool TryUpdatePhone(string phone)
    {
        if (IsPhoneValid(phone))
        {
            this.phone = phone;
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
