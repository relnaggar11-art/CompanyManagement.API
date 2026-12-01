namespace CompanyManagement.Api.Services;

public class ServiceResult
{
    public bool Succeeded { get; init; }
    public int StatusCode { get; init; }
    public string? ErrorMessage { get; init; }

    public static ServiceResult Ok(int statusCode = StatusCodes.Status204NoContent) =>
        new() { Succeeded = true, StatusCode = statusCode };

    public static ServiceResult Fail(int statusCode, string errorMessage) =>
        new() { Succeeded = false, StatusCode = statusCode, ErrorMessage = errorMessage };
}

public class ServiceResult<T> : ServiceResult
{
    public T? Data { get; init; }

    public static ServiceResult<T> Ok(T data, int statusCode = StatusCodes.Status200OK) =>
        new() { Succeeded = true, StatusCode = statusCode, Data = data };

    public new static ServiceResult<T> Fail(int statusCode, string errorMessage) =>
        new() { Succeeded = false, StatusCode = statusCode, ErrorMessage = errorMessage };
}
