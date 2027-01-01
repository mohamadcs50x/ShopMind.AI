using ShopMind.Core.DTOs.AIModels;
using ShopMind.Core.DTOs.Common;

namespace ShopMind.Core.Contracts.AIModels;

public interface IAIModelService
{
    Task<IReadOnlyList<AIModelDto>> GetAllAsync(CancellationToken ct = default);
    Task<ServiceResult<AIModelDto>> CreateAsync(SaveAIModelRequest request, CancellationToken ct = default);
    Task<ServiceResult<AIModelDto>> UpdateAsync(Guid id, SaveAIModelRequest request, CancellationToken ct = default);
    Task<ServiceResult<bool>> SetDefaultAsync(Guid id, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
}