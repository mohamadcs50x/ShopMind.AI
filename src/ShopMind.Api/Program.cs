using System.ClientModel;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;
using ShopMind.Core.Models;
using ShopMind.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapPost("/api/chat/ask", async (
    AskRequest request,
    IServiceProvider serviceProvider,
    CancellationToken ct) =>
{
    var chatClient = string.IsNullOrWhiteSpace(request.Provider)
        ? serviceProvider.GetRequiredService<IChatClient>()
        : serviceProvider.GetRequiredKeyedService<IChatClient>(request.Provider.ToLowerInvariant());

    var messages = new List<ChatMessage>
    {
        new(ChatRole.System, "تو دستیار هوشمند یک فروشگاه اینترنتی هستی. به زبان فارسی، کوتاه و مودبانه پاسخ بده."),
        new(ChatRole.User, request.Question)
    };


    try
    {
        var options = request.Mode switch
        {
            ChatMode.Marketing => new ChatOptions
            {
                Temperature = 0.9f,
                MaxOutputTokens = 400
            },
            ChatMode.Short => new ChatOptions
            {
                Temperature = 0.2f,
                MaxOutputTokens = 25
            },
            _ => new ChatOptions 
            {
                Temperature = 0.1f,
                MaxOutputTokens = 300
            }
        };
        
        var response = await chatClient.GetResponseAsync(messages,options, cancellationToken: ct);

        return Results.Ok(new
        {
            Answer = response.Text,
            Model = response.ModelId,
            FinishReason = response.FinishReason?.ToString(),
            Mode = request.Mode.ToString(),
            InputTokens = response.Usage?.InputTokenCount,
            OutputTokens = response.Usage?.OutputTokenCount
        });
    }
    catch (ClientResultException ex)
    {
        var rawBody = ex.GetRawResponse()?.Content.ToString();
        return Results.Problem(
            title: $"Upstream AI Error ({ex.Status})",
            detail: rawBody,
            statusCode: ex.Status);
    }
});

app.Run();

public sealed record AskRequest(
    string Question,
    string? Provider = null,
    ChatMode Mode = ChatMode.Support);