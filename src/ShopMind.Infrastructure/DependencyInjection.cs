using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenAI;
using ShopMind.Core.Options;

namespace ShopMind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));

        var aiOptions = configuration
            .GetSection(AIOptions.SectionName)
            .Get<AIOptions>() ?? new AIOptions();

        services.AddKeyedChatClient("github", _ =>
            CreateOpenAiCompatibleClient(aiOptions.GitHubModels));

        services.AddKeyedChatClient("gemini", _ =>
            CreateOpenAiCompatibleClient(aiOptions.Gemini));

        services.AddChatClient(sp =>
        {
            var key = aiOptions.ActiveProvider.Equals("Gemini", StringComparison.OrdinalIgnoreCase)
                ? "gemini"
                : "github";

            return sp.GetRequiredKeyedService<IChatClient>(key);
        });

        return services;
    }
    
    
    private static IChatClient CreateOpenAiCompatibleClient(AIProviderSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.ApiKey))
        {
            throw new InvalidOperationException(
                $"API Key for endpoint '{settings.Endpoint}' is missing. Check User Secrets or environment variables.");
        }

        var openAiClient = new OpenAIClient(
            new ApiKeyCredential(settings.ApiKey),
            new OpenAIClientOptions { Endpoint = new Uri(settings.Endpoint) });

        return openAiClient
            .GetChatClient(settings.ModelId)
            .AsIChatClient();
    }
}