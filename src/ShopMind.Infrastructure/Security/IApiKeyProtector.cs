using Microsoft.AspNetCore.DataProtection;

namespace ShopMind.Infrastructure.Security;

public interface IApiKeyProtector
{
    string Protect(string plainApiKey);
    string Unprotect(string encryptedApiKey);
}

public sealed class DataProtectionApiKeyProtector(IDataProtectionProvider provider) : IApiKeyProtector
{
    private readonly IDataProtector _protector =
        provider.CreateProtector("ShopMind.AIModel.ApiKey.v1");

    public string Protect(string plainApiKey)
        => string.IsNullOrEmpty(plainApiKey) ? string.Empty : _protector.Protect(plainApiKey);

    public string Unprotect(string encryptedApiKey)
        => string.IsNullOrEmpty(encryptedApiKey) ? string.Empty : _protector.Unprotect(encryptedApiKey);
}