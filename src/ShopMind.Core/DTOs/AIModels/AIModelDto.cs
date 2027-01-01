namespace ShopMind.Core.DTOs.AIModels;

public sealed record AIModelDto(
    Guid Id,
    string Name,
    string Provider,
    string Endpoint,
    string ModelId,
    bool HasApiKey,
    float DefaultTemperature,
    int DefaultMaxOutputTokens,
    bool IsEnabled,
    bool IsDefault,
    string? Notes,
    DateTime UpdatedAtUtc);