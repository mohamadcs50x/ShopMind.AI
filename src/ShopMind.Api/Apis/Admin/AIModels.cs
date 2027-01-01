using ShopMind.Core.Contracts.AIModels;
using ShopMind.Core.DTOs.AIModels;

namespace ShopMind.Api.Apis.Admin;

public static class AIModels
{
    public static RouteGroupBuilder MapAdminAIModels(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/admin/models").WithTags("Admin - AI Models");

        group.MapGet("/", async (IAIModelService service, CancellationToken ct) =>
            Results.Ok(await service.GetAllAsync(ct)));

        group.MapPost("/", async (SaveAIModelRequest request, IAIModelService service, CancellationToken ct) =>
        {
            var result = await service.CreateAsync(request, ct);
            return result.IsSuccess
                ? Results.Created($"/api/admin/models/{result.Data!.Id}", result.Data)
                : Results.Problem(detail: result.Error, statusCode: result.StatusCode);
        });

        group.MapPut("/{id:guid}", async (Guid id, SaveAIModelRequest request, IAIModelService service, CancellationToken ct) =>
        {
            var result = await service.UpdateAsync(id, request, ct);
            return result.IsSuccess
                ? Results.Ok(result.Data)
                : Results.Problem(detail: result.Error, statusCode: result.StatusCode);
        });

        group.MapPost("/{id:guid}/set-default", async (Guid id, IAIModelService service, CancellationToken ct) =>
        {
            var result = await service.SetDefaultAsync(id, ct);
            return result.IsSuccess
                ? Results.Ok(new { Message = "مدل پیش‌فرض با موفقیت تغییر کرد." })
                : Results.Problem(detail: result.Error, statusCode: result.StatusCode);
        });

        group.MapDelete("/{id:guid}", async (Guid id, IAIModelService service, CancellationToken ct) =>
        {
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return group;
    }
}