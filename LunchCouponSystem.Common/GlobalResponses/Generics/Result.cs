namespace LunchCouponSystem.Common.GlobalResponses.Generics;

public class Result<T> : Result
{
    public T? Data { get; }

    public Result(T? data, bool isSuccess, string[] errors, int statusCode) 
        : base(isSuccess, errors, statusCode)
    {
        Data = data;
    }

    public static Result<T> Success(T data, int statusCode = 200)
        => new(data, true, Array.Empty<string>(), statusCode);

    public new static Result<T> Failure(string error, int statusCode = 400)
        => new(default, false, new[] { error }, statusCode);

    public new static Result<T> Failure(string[] errors, int statusCode = 400)
        => new(default, false, errors, statusCode);
}