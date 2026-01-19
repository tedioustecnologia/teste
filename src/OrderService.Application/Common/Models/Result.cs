namespace OrderService.Application.Common.Models;

public record Error(string Code, string Message);

public class Result
{
    public bool IsSuccess { get; }
    public IReadOnlyCollection<Error> Errors { get; }

    protected Result(bool isSuccess, IEnumerable<Error> errors)
    {
        IsSuccess = isSuccess;
        Errors = errors.ToList().AsReadOnly();
    }

    public static Result Success() => new(true, Enumerable.Empty<Error>());

    public static Result Failure(IEnumerable<Error> errors) => new(false, errors);

    public static Result Failure(Error error) => new(false, new[] { error });
}

public class Result<T> : Result
{
    public T Value { get; }

    private Result(bool isSuccess, T value, IEnumerable<Error> errors) : base(isSuccess, errors)
    {
        Value = value;
    }

    public static Result<T> Success(T value) => new(true, value, Enumerable.Empty<Error>());

    public new static Result<T> Failure(IEnumerable<Error> errors) => new(false, default!, errors);

    public new static Result<T> Failure(Error error) => new(false, default!, new[] { error });
}
