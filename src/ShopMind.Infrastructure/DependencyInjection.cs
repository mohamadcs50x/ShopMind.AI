using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ShopMind.Core.Contracts.AIModels;
using ShopMind.Core.Contracts.Chat;
using ShopMind.Core.Contracts.Tokens;
using ShopMind.Core.Models.Options;
using ShopMind.Infrastructure.Contracts.Security;
using ShopMind.Infrastructure.Persistence;
using ShopMind.Infrastructure.Services.AIModels;
using ShopMind.Infrastructure.Services.Chat;
using ShopMind.Infrastructure.Services.Security;
using ShopMind.Infrastructure.Services.Tokens;

namespace ShopMind.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<AIOptions>(configuration.GetSection(AIOptions.SectionName));

        var connectionString = configuration.GetConnectionString("Postgres")
                               ?? throw new InvalidOperationException("Connection string 'Postgres' is missing.");

        services.AddDbContext<ShopMindDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddDataProtection()
            .SetApplicationName("ShopMind.AI")
            .PersistKeysToDbContext<ShopMindDbContext>();

        services.AddMemoryCache();

        services.AddSingleton<IKeyProtector, DataProtectionKeyProtector>();
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<IModelResolver, ModelResolver>();

        services.AddScoped<IAIModelService, AIModelService>();
        services.AddScoped<IChatService, ChatService>();

        return services;
    }
}