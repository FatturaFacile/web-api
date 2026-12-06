// <copyright file="ProtectedUserStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// The Identity user store that protects the second factor material at rest: the authenticator key is stored encrypted
/// (Data Protection) and the recovery codes are stored as SHA-256 hashes, so a database dump reveals neither.
/// </summary>
public sealed class ProtectedUserStore : UserStore<ApplicationUser, IdentityRole<Guid>, ApplicationDbContext, Guid, IdentityUserClaim<Guid>, IdentityUserRole<Guid>, IdentityUserLogin<Guid>, IdentityUserToken<Guid>, IdentityRoleClaim<Guid>>
{
    private const char CodeSeparator = ';';
    private const string LoginProvider = "[AspNetUserStore]";
    private const string RecoveryCodesTokenName = "RecoveryCodes";

    private readonly ISecretProtector _protector;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProtectedUserStore"/> class.
    /// </summary>
    /// <param name="context">The database context.</param>
    /// <param name="protector">The secret protector.</param>
    /// <param name="describer">The Identity error describer.</param>
    public ProtectedUserStore(ApplicationDbContext context, ISecretProtector protector, IdentityErrorDescriber? describer = null)
        : base(context, describer)
    {
        ArgumentNullException.ThrowIfNull(protector);
        _protector = protector;
    }

    /// <summary>
    /// Hashes a recovery code the way it is stored: trimmed, without dashes, upper case.
    /// </summary>
    /// <param name="code">The recovery code.</param>
    /// <returns>The hash (hexadecimal).</returns>
    public static string HashRecoveryCode(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        var normalized = code.Trim().Replace('-', ' ').Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
    }

    /// <inheritdoc/>
    public override async Task<string?> GetAuthenticatorKeyAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var stored = await base.GetAuthenticatorKeyAsync(user, cancellationToken).ConfigureAwait(false);
        return string.IsNullOrEmpty(stored) ? null : _protector.Unprotect(stored);
    }

    /// <inheritdoc/>
    public override Task SetAuthenticatorKeyAsync(ApplicationUser user, string key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        return base.SetAuthenticatorKeyAsync(user, _protector.Protect(key), cancellationToken);
    }

    /// <inheritdoc/>
    public override Task ReplaceCodesAsync(ApplicationUser user, IEnumerable<string> recoveryCodes, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recoveryCodes);
        return base.ReplaceCodesAsync(user, recoveryCodes.Select(HashRecoveryCode), cancellationToken);
    }

    /// <inheritdoc/>
    public override Task<bool> RedeemCodeAsync(ApplicationUser user, string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return RedeemCoreAsync(user, code, cancellationToken);
    }

    private async Task<bool> RedeemCoreAsync(ApplicationUser user, string code, CancellationToken cancellationToken)
    {
        var merged = await GetTokenAsync(user, LoginProvider, RecoveryCodesTokenName, cancellationToken).ConfigureAwait(false) ?? string.Empty;
        var hash = HashRecoveryCode(code);
        var codes = merged.Split(CodeSeparator, StringSplitOptions.RemoveEmptyEntries);
        if (!codes.Contains(hash, StringComparer.Ordinal))
        {
            return false;
        }

        var remaining = codes.Where(c => !string.Equals(c, hash, StringComparison.Ordinal));
        await SetTokenAsync(user, LoginProvider, RecoveryCodesTokenName, string.Join(CodeSeparator, remaining), cancellationToken).ConfigureAwait(false);
        return true;
    }
}
