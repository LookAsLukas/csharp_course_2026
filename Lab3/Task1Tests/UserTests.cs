using Lab3.Task1;

namespace Lab3.Task1Tests;

public class UserTests
{
    [Test]
    public void GetUserFullName_ReturnsNameAndSurname()
    {
        User user = new User("ivanov", "qwerty123", "Иван", "Иванов", "1234567890", "+79001234567");

        string actual = user.GetUserFullName();

        Assert.That(actual, Is.EqualTo("Иван Иванов"));
    }

    [Test]
    public void TryUpdatePhone_ValidPhone_ReturnsTrueAndChangesPhone()
    {
        User user = new User("ivanov", "qwerty123", "Иван", "Иванов", "1234567890", "+79001234567");

        bool result = user.TryUpdatePhone("+79009998877");

        Assert.That(result, Is.True);
        Assert.That(user.phone, Is.EqualTo("+79009998877"));
    }

    [Test]
    public void TryUpdatePhone_InvalidPhone_ReturnsFalseAndKeepsOldPhone()
    {
        User user = new User("ivanov", "qwerty123", "Иван", "Иванов", "1234567890", "+79001234567");

        bool result = user.TryUpdatePhone("abc");

        Assert.That(result, Is.False);
        Assert.That(user.phone, Is.EqualTo("+79001234567"));
    }
}
