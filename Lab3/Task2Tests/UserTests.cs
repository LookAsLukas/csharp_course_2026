using Lab3.Task2;

namespace Lab3.Task2Tests;

public class UserTests
{
    [Test]
    public void UserInitializer_SetsPropertiesAndId()
    {
        User user = new User
        {
            Login = "ivanov",
            Name = "Иван",
            Surname = "Иванов",
            Phone = "+79001234567"
        };

        Assert.That(user.GetUserFullName(), Is.EqualTo("Иван Иванов"));
        Assert.That(user.Id, Is.Not.EqualTo(Guid.Empty));
    }

    [Test]
    public void PhoneSetter_ValidPhone_ChangesPhone()
    {
        User user = new User { Phone = "+79001234567" };
        user.Phone = "+79009998877";
        Assert.That(user.Phone, Is.EqualTo("+79009998877"));
    }

    [Test]
    public void PhoneSetter_InvalidPhone_ThrowsArgumentException()
    {
        User user = new User { Phone = "+79001234567" };
        Assert.Throws<ArgumentException>(() => user.Phone = "abc");
        Assert.That(user.Phone, Is.EqualTo("+79001234567"));
    }

    [Test]
    public void UserCreator_CreateUser_SetsPasswordHash()
    {
        User user = UserCreator.CreateUser("ivanov", "qwerty123", "Иван", "Иванов", "1234567890", "+79001234567");

        Assert.That(user.PasswordHash, Is.Not.Null);
        Assert.That(user.PasswordHash, Is.Not.EqualTo("qwerty123"));

        User again = UserCreator.CreateUser("ivanov", "qwerty123", "Иван", "Иванов", "1234567890", "+79001234567");
        Assert.That(again.PasswordHash, Is.EqualTo(user.PasswordHash));
    }
}
