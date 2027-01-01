using ShopMind.Core.Enums.Chat;

namespace ShopMind.Core.DTOs.Chat;

public sealed record AskRequest(
    string Question,
    string? ModelName = null,
    ChatMode Mode = ChatMode.Support);