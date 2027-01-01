using System.ClientModel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using OpenAI;
using ShopMind.Core.Contracts.AIModels;
using ShopMind.Core.Models.AIModels;
using ShopMind.Infrastructure.Contracts.Security;
using ShopMind.Infrastructure.Persistence;

namespace ShopMind.Infrastructure.Services.AIModels;

public sealed class ModelResolver(
    IServiceScopeFactory scopeFactory,
    IMemoryCache cache,
    IKeyProtector protector) : IModelResolver
{
    private CancellationTokenSource _resetCacheToken = new();

    public async Task<ResolvedModel> ResolveAsync(string? modelName = null, CancellationToken ct = default)
    {
        var cacheKey = $"ai_model:{(string.IsNullOrWhiteSpace(modelName) ? "__default__" : modelName.ToLowerInvariant())}";

        if (cache.TryGetValue(cacheKey, out ResolvedModel? cached) && cached is not null)
            return cached;

        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopMindDbContext>();

        var profile = string.IsNullOrWhiteSpace(modelName)
            ? await db.AIModels.AsNoTracking()
                .FirstOrDefaultAsync(x => x.IsEnabled && x.IsDefault, ct)
            : await db.AIModels.AsNoTracking()
                .FirstOrDefaultAsync(x => x.IsEnabled && x.Name.ToLower() == modelName.ToLower(), ct);

        if (profile is null)
        {
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(modelName)
                    ? "هیچ مدل پیش‌فرض فعالی در دیتابیس یافت نشد."
                    : $"مدل فعال با نام '{modelName}' یافت نشد.");
        }

        var apiKey = protector.Unprotect(profile.EncryptedApiKey);
        if (string.IsNullOrWhiteSpace(apiKey) && profile.RequiresApiKey())
            throw new InvalidOperationException($"کلید API برای مدل '{profile.Name}' ثبت نشده است.");

        var openAiClient = new OpenAIClient(
            new ApiKeyCredential(string.IsNullOrWhiteSpace(apiKey) ? "ollama" : apiKey),
            new OpenAIClientOptions { Endpoint = new Uri(profile.Endpoint) });

        var adapter = openAiClient.GetChatClient(profile.ModelId).AsIChatClient();
        var resolved = new ResolvedModel(adapter, profile);

        var entryOptions = new MemoryCacheEntryOptions()
            .AddExpirationToken(new CancellationChangeToken(_resetCacheToken.Token))
            .SetSlidingExpiration(TimeSpan.FromHours(1));

        cache.Set(cacheKey, resolved, entryOptions);
        return resolved;
    }

    public void InvalidateCache()
    {
        var oldCts = Interlocked.Exchange(ref _resetCacheToken, new CancellationTokenSource());
        oldCts.Cancel();
        oldCts.Dispose();
    }
}