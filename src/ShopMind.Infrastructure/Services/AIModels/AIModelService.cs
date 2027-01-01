using Microsoft.EntityFrameworkCore;
using ShopMind.Core.Contracts.AIModels;
using ShopMind.Core.DTOs.AIModels;
using ShopMind.Core.DTOs.Common;
using ShopMind.Core.Entities;
using ShopMind.Infrastructure.Contracts.Security;
using ShopMind.Infrastructure.Persistence;

namespace ShopMind.Infrastructure.Services.AIModels;

public sealed class AIModelService(
    ShopMindDbContext db,
    IKeyProtector protector,
    IModelResolver resolver) : IAIModelService
{
    public async Task<IReadOnlyList<AIModelDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await db.AIModels
            .AsNoTracking()
            .OrderByDescending(x => x.IsDefault)
            .ThenBy(x => x.Name)
            .Select(x => ToDto(x))
            .ToListAsync(ct);
    }

    public async Task<ServiceResult<AIModelDto>> CreateAsync(SaveAIModelRequest request, CancellationToken ct = default)
    {
        var normalizedName = request.Name.Trim();
        if (await db.AIModels.AnyAsync(x => x.Name.ToLower() == normalizedName.ToLower(), ct))
            return ServiceResult<AIModelDto>.Fail($"مدل با نام '{normalizedName}' قبلاً ثبت شده است.", 409);

        var encryptedKey = string.IsNullOrWhiteSpace(request.ApiKey)
            ? string.Empty
            : protector.Protect(request.ApiKey);

        AIModel entity;
        try
        {
            entity = AIModel.Create(
                request.Name,
                request.Provider,
                request.Endpoint,
                request.ModelId,
                encryptedKey,
                request.DefaultTemperature,
                request.DefaultMaxOutputTokens,
                request.IsEnabled,
                request.IsDefault,
                request.Notes);
        }
        catch (ArgumentException ex)
        {
            return ServiceResult<AIModelDto>.Fail(ex.Message, 400);
        }

        if (entity.IsDefault)
            await db.AIModels.ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDefault, false), ct);

        db.AIModels.Add(entity);
        await db.SaveChangesAsync(ct);
        resolver.InvalidateCache();

        return ServiceResult<AIModelDto>.Ok(ToDto(entity), 201);
    }

    public async Task<ServiceResult<AIModelDto>> UpdateAsync(Guid id, SaveAIModelRequest request, CancellationToken ct = default)
    {
        var entity = await db.AIModels.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null)
            return ServiceResult<AIModelDto>.Fail("مدل مورد نظر پیدا نشد.", 404);

        var normalizedName = request.Name.Trim();
        var duplicateName = await db.AIModels.AnyAsync(
            x => x.Id != id && x.Name.ToLower() == normalizedName.ToLower(), ct);

        if (duplicateName)
            return ServiceResult<AIModelDto>.Fail($"نام '{normalizedName}' قبلاً برای مدل دیگری ثبت شده است.", 409);

        var wasDefault = entity.IsDefault;

        try
        {
            entity.Update(
                request.Name,
                request.Provider,
                request.Endpoint,
                request.ModelId,
                request.DefaultTemperature,
                request.DefaultMaxOutputTokens,
                request.IsEnabled,
                request.IsDefault,
                request.Notes);
        }
        catch (ArgumentException ex)
        {
            return ServiceResult<AIModelDto>.Fail(ex.Message, 400);
        }

        if (!string.IsNullOrWhiteSpace(request.ApiKey))
            entity.SetEncryptedApiKey(protector.Protect(request.ApiKey));

        if (request.IsDefault && !wasDefault)
        {
            await db.AIModels
                .Where(x => x.Id != id && x.IsDefault)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDefault, false), ct);
        }

        await db.SaveChangesAsync(ct);
        resolver.InvalidateCache();

        return ServiceResult<AIModelDto>.Ok(ToDto(entity));
    }

    public async Task<ServiceResult<bool>> SetDefaultAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await db.AIModels.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (entity is null)
            return ServiceResult<bool>.Fail("مدل با این شناسه پیدا نشد.", 404);

        try
        {
            entity.MarkAsDefault();
        }
        catch (InvalidOperationException ex)
        {
            return ServiceResult<bool>.Fail(ex.Message, 400);
        }

        await db.AIModels
            .Where(x => x.Id != id && x.IsDefault)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.IsDefault, false), ct);

        await db.SaveChangesAsync(ct);
        resolver.InvalidateCache();

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var deleted = await db.AIModels.Where(x => x.Id == id).ExecuteDeleteAsync(ct);
        if (deleted == 0)
            return false;

        resolver.InvalidateCache();
        return true;
    }

    private static AIModelDto ToDto(AIModel m) => new(
        m.Id,
        m.Name,
        m.Provider,
        m.Endpoint,
        m.ModelId,
        !string.IsNullOrEmpty(m.EncryptedApiKey),
        m.DefaultTemperature,
        m.DefaultMaxOutputTokens,
        m.IsEnabled,
        m.IsDefault,
        m.Notes,
        m.UpdatedAtUtc);
}