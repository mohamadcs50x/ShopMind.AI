using System.ClientModel;
using Microsoft.Extensions.AI;
using ShopMind.Core.Contracts.AIModels;
using ShopMind.Core.Contracts.Chat;
using ShopMind.Core.Contracts.Tokens;
using ShopMind.Core.DTOs.Chat;
using ShopMind.Core.Enums.Chat;
using ShopMind.Core.Models.AIModels;

namespace ShopMind.Infrastructure.Services.Chat;

public sealed class ChatService(
    IModelResolver modelResolver,
    ITokenService tokenService) : IChatService
{
    private const int MaxQuestionTokens = 500;

    public async Task<ChatExecutionResult> AskAsync(AskRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
            return ChatExecutionResult.Fail("ورودی نامعتبر", "متن سوال نمی‌تواند خالی باشد.", 400);

        var estimatedTokens = tokenService.CountTokens(request.Question);
        if (estimatedTokens > MaxQuestionTokens)
        {
            return ChatExecutionResult.Fail(
                "سوال طولانی",
                $"سوال شما طولانی است ({estimatedTokens} توکن). حداکثر مجاز {MaxQuestionTokens} توکن است.",
                400);
        }

        ResolvedModel resolved;
        try
        {
            resolved = await modelResolver.ResolveAsync(request.ModelName, ct);
        }
        catch (InvalidOperationException ex)
        {
            return ChatExecutionResult.Fail("مدل یافت نشد", ex.Message, 404);
        }

        var options = request.Mode switch
        {
            ChatMode.Marketing => new ChatOptions { Temperature = 0.9f, MaxOutputTokens = 400 },
            ChatMode.Short => new ChatOptions { Temperature = 0.2f, MaxOutputTokens = 25 },
            _ => new ChatOptions
            {
                Temperature = resolved.Profile.DefaultTemperature,
                MaxOutputTokens = resolved.Profile.DefaultMaxOutputTokens
            }
        };

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, "تو دستیار هوشمند یک فروشگاه اینترنتی هستی. به زبان فارسی، کوتاه و مودبانه پاسخ بده."),
            new(ChatRole.User, request.Question)
        };

        try
        {
            var response = await resolved.Adapter.GetResponseAsync(messages, options, cancellationToken: ct);

            return ChatExecutionResult.Ok(new AskResponse(
                Answer: response.Text ?? string.Empty,
                ModelProfile: resolved.Profile.Name,
                ModelId: response.ModelId ?? resolved.Profile.ModelId,
                FinishReason: response.FinishReason?.ToString(),
                Mode: request.Mode.ToString(),
                InputTokens: response.Usage?.InputTokenCount,
                OutputTokens: response.Usage?.OutputTokenCount));
        }
        catch (ClientResultException ex)
        {
            var rawBody = ex.GetRawResponse()?.Content.ToString() ?? ex.Message;
            return ChatExecutionResult.Fail($"Upstream AI Error ({ex.Status})", rawBody, ex.Status);
        }
    }
}