using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ShopMind.Core.Entities;
using ShopMind.Core.Models.Options;
using ShopMind.Infrastructure.Contracts.Security;

namespace ShopMind.Infrastructure.Persistence.Seeders;

public static class AIModelSeeder
{
    public static async Task SeedAsync(
        ShopMindDbContext db,
        IOptions<AIOptions> aiOptions,
        IKeyProtector protector,
        CancellationToken ct = default)
    {
        if (await db.AIModels.AnyAsync(ct))
            return;

        var opts = aiOptions.Value;
        var models = new List<AIModel>();

        if (!string.IsNullOrWhiteSpace(opts.Gemini.ApiKey))
        {
            models.Add(AIModel.Create(
                name: "gemini-fast",
                provider: "Gemini",
                endpoint: opts.Gemini.Endpoint,
                modelId: opts.Gemini.ModelId,
                encryptedApiKey: protector.Protect(opts.Gemini.ApiKey),
                defaultTemperature: 0.2f,
                defaultMaxOutputTokens: 800,
                isEnabled: true,
                isDefault: true,
                notes: "مدل پیش‌فرض جمینی (Seed اولیه)"));
        }

        if (!string.IsNullOrWhiteSpace(opts.GitHubModels.ApiKey))
        {
            models.Add(AIModel.Create(
                name: "github-gpt4o-mini",
                provider: "GitHubModels",
                endpoint: opts.GitHubModels.Endpoint,
                modelId: opts.GitHubModels.ModelId,
                encryptedApiKey: protector.Protect(opts.GitHubModels.ApiKey),
                defaultTemperature: 0.2f,
                defaultMaxOutputTokens: 800,
                isEnabled: true,
                isDefault: models.Count == 0,
                notes: "مدل گیت‌هاب/آژور"));
        }

        if (models.Count > 0)
        {
            db.AIModels.AddRange(models);
            await db.SaveChangesAsync(ct);
        }
    }
}