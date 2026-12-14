// <copyright file="HybridPasswordHasher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using BCrypt.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// Temporary hybrid <see cref="IPasswordHasher{TUser}"/> for migrating legacy Laravel bcrypt ("$2y$") password
/// hashes to ASP.NET Core Identity PBKDF2 without forcing password resets.
/// </summary>
/// <param name="optionsAccessor">Optional ASP.NET Core Identity password hasher options.</param>
public sealed class HybridPasswordHasher(IOptions<PasswordHasherOptions>? optionsAccessor = null) : IPasswordHasher<ApplicationUser>
{
    private readonly PasswordHasher<ApplicationUser> _pbkdf2Hasher = new(optionsAccessor);

    /// <inheritdoc/>
    public string HashPassword(ApplicationUser user, string password)
    {
        ArgumentNullException.ThrowIfNull(password);
        return _pbkdf2Hasher.HashPassword(user, password);
    }

    /// <inheritdoc/>
    public PasswordVerificationResult VerifyHashedPassword(ApplicationUser user, string hashedPassword, string providedPassword)
    {
        ArgumentNullException.ThrowIfNull(hashedPassword);
        ArgumentNullException.ThrowIfNull(providedPassword);

        return IsBcryptHash(hashedPassword)
            ? VerifyLegacyBcrypt(hashedPassword, providedPassword)
            : _pbkdf2Hasher.VerifyHashedPassword(user, hashedPassword, providedPassword);
    }

    private static bool IsBcryptHash(string hashedPassword) =>
        hashedPassword.StartsWith("$2y$", StringComparison.Ordinal) ||
        hashedPassword.StartsWith("$2a$", StringComparison.Ordinal) ||
        hashedPassword.StartsWith("$2b$", StringComparison.Ordinal);

    private static PasswordVerificationResult VerifyLegacyBcrypt(string hashedPassword, string providedPassword)
    {
        var normalizedHash = hashedPassword.StartsWith("$2y$", StringComparison.Ordinal)
            ? $"$2b${hashedPassword.AsSpan(4)}"
            : hashedPassword;

        try
        {
            return BCrypt.Net.BCrypt.Verify(providedPassword, normalizedHash)
                ? PasswordVerificationResult.SuccessRehashNeeded
                : PasswordVerificationResult.Failed;
        }
        catch (SaltParseException)
        {
            return PasswordVerificationResult.Failed;
        }
        catch (ArgumentException)
        {
            return PasswordVerificationResult.Failed;
        }
    }
}
