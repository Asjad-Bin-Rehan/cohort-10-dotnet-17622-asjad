using Microsoft.AspNetCore.Identity;
using TaskManager.Domain.Entities;
using IAppPasswordHasher = TaskManager.Application.Abstractions.IPasswordHasher;

namespace TaskManager.Infrastructure.Security;

/// <summary>
/// Adapts ASP.NET Core Identity's PBKDF2 password hasher to the application's <see cref="IAppPasswordHasher"/>.
/// </summary>
public sealed class IdentityPasswordHasher : IAppPasswordHasher
{
    // The default Identity hasher does not use the user instance; a placeholder satisfies the API.
    private static readonly User Placeholder = new();
    private readonly PasswordHasher<User> _inner = new();

    public string Hash(string password)
    {
        ArgumentException.ThrowIfNullOrEmpty(password);
        return _inner.HashPassword(Placeholder, password);
    }

    public bool Verify(string passwordHash, string providedPassword)
    {
        if (string.IsNullOrEmpty(passwordHash) || string.IsNullOrEmpty(providedPassword))
        {
            return false;
        }

        return _inner.VerifyHashedPassword(Placeholder, passwordHash, providedPassword)
            != PasswordVerificationResult.Failed;
    }
}
