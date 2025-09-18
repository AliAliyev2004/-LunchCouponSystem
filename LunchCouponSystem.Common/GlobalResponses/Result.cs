namespace LunchCouponSystem.Common.GlobalResponses;

public class Result
{
    public bool IsSuccess { get; }
    public string[] Errors { get; }
    public int StatusCode { get; }

    protected Result(bool isSuccess, string[] errors, int statusCode)
    {
        IsSuccess = isSuccess;
        Errors = errors;
        StatusCode = statusCode;
    }

    public static Result Success(int statusCode = 200)
        => new Result(true, Array.Empty<string>(), statusCode);

    public static Result Failure(string error, int statusCode = 400)
        => new Result(false, new[] { error }, statusCode);

    public static Result Failure(string[] errors, int statusCode = 400)
        => new Result(false, errors, statusCode);
}
