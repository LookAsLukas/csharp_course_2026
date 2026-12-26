using Lab6.Task1;

namespace Lab6.Task1Tests;

public class ResultTests
{
    [Test]
    public void Success_HasValueAndIsSuccess()
    {
        Result<int> result = Result<int>.Success(42);

        Assert.That(result.IsSuccess, Is.True);
        Assert.That(result.Value, Is.EqualTo(42));
        Assert.That(result.Error, Is.Null);
    }

    [Test]
    public void Failure_HasErrorAndIsNotSuccess()
    {
        Result<int> result = Result<int>.Failure("товар не найден");

        Assert.That(result.IsSuccess, Is.False);
        Assert.That(result.Error, Is.EqualTo("товар не найден"));
        Assert.That(result.Value, Is.EqualTo(0));
    }

    [Test]
    public void ResultWithoutValue_Works()
    {
        Result success = Result.Success();
        Result failure = Result.Failure("ошибка");

        Assert.That(success.IsSuccess, Is.True);
        Assert.That(failure.IsSuccess, Is.False);
        Assert.That(failure.Error, Is.EqualTo("ошибка"));
    }
}
