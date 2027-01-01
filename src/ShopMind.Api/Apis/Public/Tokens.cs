using ShopMind.Core.Contracts.Tokens;
using ShopMind.Core.DTOs.Tokens;

namespace ShopMind.Api.Apis.Public;

public static class Tokens
{
    public static RouteGroupBuilder MapPublicTokens(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tokens").WithTags("Public - Tokens");

        group.MapPost("/analyze", (AnalyzeTokenRequest request, ITokenService service) =>
            Results.Ok(service.Analyze(request.Text)));

        return group;
    }
}