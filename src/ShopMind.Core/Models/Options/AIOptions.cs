namespace ShopMind.Core.Models.Options;

public sealed class AIOptions
{
    public const string SectionName = "AI";

    public string ActiveProvider { get; set; } = "Gemini";
    public AIProviderSettings GitHubModels { get; set; } = new();
    public AIProviderSettings Gemini { get; set; } = new();
}