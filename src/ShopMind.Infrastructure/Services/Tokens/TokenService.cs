using Microsoft.ML.Tokenizers;
using ShopMind.Core.Contracts.Tokens;
using ShopMind.Core.DTOs.Tokens;

namespace ShopMind.Infrastructure.Services.Tokens;

public sealed class TokenService : ITokenService
{
    private readonly Tokenizer _tokenizer = TiktokenTokenizer.CreateForModel("gpt-4o-mini");

    public int CountTokens(string text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        return _tokenizer.CountTokens(text);
    }

    public TokenAnalysisResult Analyze(string text)
    {
        if (string.IsNullOrEmpty(text))
            return new TokenAnalysisResult(0, 0, []);

        var encodedTokens = _tokenizer.EncodeToTokens(text, out _);
        var pieces = encodedTokens
            .Select(t => new TokenPiece(t.Id, t.Value))
            .ToList();

        return new TokenAnalysisResult(pieces.Count, text.Length, pieces);
    }

    public string TruncateToMaxTokens(string text, int maxTokens)
    {
        if (string.IsNullOrEmpty(text) || maxTokens <= 0)
            return string.Empty;

        var cutIndex = _tokenizer.GetIndexByTokenCount(text, maxTokens, out _, out _);
        return cutIndex >= text.Length ? text : text[..cutIndex];
    }
}