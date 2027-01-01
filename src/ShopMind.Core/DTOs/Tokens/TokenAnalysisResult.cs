namespace ShopMind.Core.DTOs.Tokens;

public sealed record TokenAnalysisResult(
    int TokenCount,
    int CharacterCount,
    IReadOnlyList<TokenPiece> Tokens);