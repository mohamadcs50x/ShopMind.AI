using ShopMind.Core.DTOs.Chat;

namespace ShopMind.Core.Contracts.Chat;

public interface IChatService
{
    Task<ChatExecutionResult> AskAsync(AskRequest request, CancellationToken ct = default);
}