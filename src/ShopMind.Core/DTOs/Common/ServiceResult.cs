namespace ShopMind.Core.DTOs.Common;

public sealed record ServiceResult<T>(
    bool IsSuccess,
    T? Data = default,
    string? Error = null,
    int StatusCode = 200)
{
    public static ServiceResult<T> Ok(T data, int statusCode = 200) =>
        new(true, data, null, statusCode);

    public static ServiceResult<T> Fail(string error, int statusCode = 400) =>
        new(false, default, error, statusCode);
}