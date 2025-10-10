namespace Shared.Common.Models;

/// <summary>
/// Represents the result of an operation with success/failure status
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string Error { get; }
    public bool IsFailure => !IsSuccess;

    protected Result(bool isSuccess, string error)
    {
        if (isSuccess && error != null)
            throw new InvalidOperationException("Success result cannot have an error");
        if (!isSuccess && error == null)
            throw new InvalidOperationException("Failure result must have an error");

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Ok() => new Result(true, null!);
    public static Result Fail(string error) => new Result(false, error);
    public static Result<T> Ok<T>(T value) => new Result<T>(value, true, null!);
    public static Result<T> Fail<T>(string error) => new Result<T>(default!, false, error);
}

/// <summary>
/// Represents the result of an operation with a return value
/// </summary>
public class Result<T> : Result
{
    public T Value { get; }

    protected internal Result(T value, bool isSuccess, string error)
        : base(isSuccess, error)
    {
        Value = value;
    }
}
