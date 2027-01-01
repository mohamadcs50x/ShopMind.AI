namespace ShopMind.Core.DTOs.Chat;

public sealed record AskResponse(
    string Answer,
    string ModelProfile,
    string ModelId,
    string? FinishReason,
    string Mode,
    long? InputTokens,
    long? OutputTokens);