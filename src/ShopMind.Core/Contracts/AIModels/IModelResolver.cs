using ShopMind.Core.Models.AIModels;

namespace ShopMind.Core.Contracts.AIModels;

public interface IModelResolver
{
    Task<ResolvedModel> ResolveAsync(string? modelName = null, CancellationToken ct = default);
    void InvalidateCache();
}