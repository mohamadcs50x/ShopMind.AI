namespace ShopMind.Core.DTOs.Chat;

public sealed record ChatExecutionResult(
    bool IsSuccess,
    AskResponse? Data = null,
    string? ErrorTitle = null,
    string? ErrorDetail = null,
    int StatusCode = 200)
{
    public static ChatExecutionResult Ok(AskResponse data) =>
        new(true, data, null, null, 200);

    public static ChatExecutionResult Fail(string title, string detail, int statusCode) =>
        new(false, null, title, detail, statusCode);
}