using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ShopMind.Api.Apis.Admin;
using ShopMind.Api.Apis.Public;
using ShopMind.Core.Models.Options;
using ShopMind.Infrastructure;
using ShopMind.Infrastructure.Contracts.Security;
using ShopMind.Infrastructure.Persistence;
using ShopMind.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ShopMindDbContext>();
    await db.Database.MigrateAsync();

    var aiOpts = scope.ServiceProvider.GetRequiredService<IOptions<AIOptions>>();
    var protector = scope.ServiceProvider.GetRequiredService<IKeyProtector>();
    await AIModelSeeder.SeedAsync(db, aiOpts, protector);
}

app.MapAdminAIModels();
app.MapPublicChat();
app.MapPublicTokens();

app.Run();