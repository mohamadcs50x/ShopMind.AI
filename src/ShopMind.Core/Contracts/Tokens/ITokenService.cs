using ShopMind.Core.DTOs.Tokens;

namespace ShopMind.Core.Contracts.Tokens;

public interface ITokenService
{
    int CountTokens(string text);
    TokenAnalysisResult Analyze(string text);
    string TruncateToMaxTokens(string text, int maxTokens);
}