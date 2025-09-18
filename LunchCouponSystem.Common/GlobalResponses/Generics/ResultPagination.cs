namespace LunchCouponSystem.Common.GlobalResponses.Generics;
public class ResultPagination<T> : Result<Pagination<T>>
{

    public IReadOnlyCollection<T> Items => Data?.Items ?? Array.Empty<T>();

    private ResultPagination(
        Pagination<T>? data,
        bool isSuccess,
        string[] errors,
        int statusCode)
        : base(data, isSuccess, errors, statusCode)
    {
    }

    public static ResultPagination<T> Success(
        IReadOnlyCollection<T> items,
        int totalCount,
        int pageNumber,
        int pageSize,
        int statusCode = 200)
    {
        var pagination = new Pagination<T>(items, totalCount, pageNumber, pageSize);
        return new ResultPagination<T>(pagination, true, Array.Empty<string>(), statusCode);
    }

    public new static ResultPagination<T> Failure(string error, int statusCode = 400)
        => new(null, false, new[] { error }, statusCode);

    public new static ResultPagination<T> Failure(string[] errors, int statusCode = 400)
        => new(null, false, errors, statusCode);
}