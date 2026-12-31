namespace ShopMind.Core.Options;

public sealed class AIOptions
{
    public const string SectionName = "AI";

    public string ActiveProvider { get; set; } = "GiHubModels";
    
    public AIProviderSettings GitHubModels { get; set; } = new();
    
    public AIProviderSettings Gemini { get; set; } = new();
}

public sealed class AIProviderSettings
{
    public  string Endpoint { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
    
    public string ApiKey { get; set; } = string.Empty;

}