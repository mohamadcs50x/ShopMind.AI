using Microsoft.AspNetCore.DataProtection;
using ShopMind.Infrastructure.Contracts.Security;

namespace ShopMind.Infrastructure.Services.Security;

public sealed class DataProtectionKeyProtector(IDataProtectionProvider provider) : IKeyProtector
{
    private readonly IDataProtector _protector =
        provider.CreateProtector("ShopMind.AIModel.ApiKey.v1");

    public string Protect(string plainText)
        => string.IsNullOrEmpty(plainText) ? string.Empty : _protector.Protect(plainText);

    public string Unprotect(string cipherText)
        => string.IsNullOrEmpty(cipherText) ? string.Empty : _protector.Unprotect(cipherText);
}