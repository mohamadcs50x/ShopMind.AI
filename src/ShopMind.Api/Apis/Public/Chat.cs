using ShopMind.Core.Contracts.Chat;
using ShopMind.Core.DTOs.Chat;

namespace ShopMind.Api.Apis.Public;

public static class Chat
{
    public static RouteGroupBuilder MapPublicChat(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/chat").WithTags("Public - Chat");

        group.MapPost("/ask", async (AskRequest request, IChatService service, CancellationToken ct) =>
        {
            var result = await service.AskAsync(request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Data)
                : Results.Problem(title: result.ErrorTitle, detail: result.ErrorDetail, statusCode: result.StatusCode);
        });

        return group;
    }
}