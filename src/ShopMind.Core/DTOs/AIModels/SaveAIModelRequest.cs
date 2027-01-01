namespace ShopMind.Core.DTOs.AIModels;

public sealed record SaveAIModelRequest(
    string Name,
    string Provider,
    string Endpoint,
    string ModelId,
    string? ApiKey,
    float DefaultTemperature = 0.2f,
    int DefaultMaxOutputTokens = 800,
    bool IsEnabled = true,
    bool IsDefault = false,
    string? Notes = null);