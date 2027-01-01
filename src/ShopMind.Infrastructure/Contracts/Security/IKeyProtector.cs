namespace ShopMind.Infrastructure.Contracts.Security;

public interface IKeyProtector
{
    string Protect(string plainText);
    string Unprotect(string cipherText);
}