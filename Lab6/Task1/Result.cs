namespace Lab6.Task1;

public readonly struct VoidResult { }

public class Result<T>
{
    public bool IsSuccess { get; }
    public T Value { get; }
    public string Error { get; }

    private Result(bool isSuccess, T value, string error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result<T> Success(T value)
    {
        return new Result<T>(true, value, null);
    }

    public static Result<T> Failure(string errorMessage)
    {
        return new Result<T>(false, default, errorMessage);
    }
}

public class Result
{
    public bool IsSuccess { get; }
    public string Error { get; }
    public VoidResult Value { get; }

    private Result(bool isSuccess, VoidResult value, string error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }

    public static Result Success()
    {
        return new Result(true, default, null);
    }

    public static Result Failure(string errorMessage)
    {
        return new Result(false, default, errorMessage);
    }
}
