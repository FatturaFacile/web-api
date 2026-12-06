// <copyright file="TwoFactorGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// <see cref="ITwoFactorGateway"/> over the Identity authenticator key and recovery code stores (protected at rest by
/// <see cref="ProtectedUserStore"/>).
/// </summary>
/// <param name="users">The user manager.</param>
/// <param name="context">The database context.</param>
/// <param name="clock">The clock.</param>
public sealed class TwoFactorGateway(UserManager<ApplicationUser> users, ApplicationDbContext context, IDateTimeProvider clock) : ITwoFactorGateway
{
    /// <summary>
    /// The issuer shown by authenticator apps.
    /// </summary>
    public const string Issuer = "FatturaFacile";

    /// <summary>
    /// The number of recovery codes issued at once.
    /// </summary>
    public const int RecoveryCodeCount = 10;

    private const string LoginProvider = "[AspNetUserStore]";

    /// <inheritdoc/>
    public async Task<TwoFactorState> GetStateAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(userId, cancellationToken).ConfigureAwait(false);
        var key = await users.GetAuthenticatorKeyAsync(user).ConfigureAwait(false);
        var remaining = user.TwoFactorEnabled ? await users.CountRecoveryCodesAsync(user).ConfigureAwait(false) : 0;
        return new TwoFactorState(user.TwoFactorEnabled, !user.TwoFactorEnabled && !string.IsNullOrEmpty(key), user.TwoFactorConfirmedAt, remaining);
    }

    /// <inheritdoc/>
    public async Task<TotpSetup> BeginTotpSetupAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(userId, cancellationToken).ConfigureAwait(false);
        _ = await users.ResetAuthenticatorKeyAsync(user).ConfigureAwait(false);
        var key = await users.GetAuthenticatorKeyAsync(user).ConfigureAwait(false) ?? string.Empty;
        var label = Uri.EscapeDataString(Issuer) + ":" + Uri.EscapeDataString(user.Email ?? user.UserName ?? string.Empty);
        var uri = $"otpauth://totp/{label}?secret={key}&issuer={Uri.EscapeDataString(Issuer)}&digits=6";
        return new TotpSetup(key, uri);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<string>?> ConfirmTotpAsync(Guid userId, string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return ConfirmTotpCoreAsync(userId, code, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<bool> VerifyAsync(Guid userId, string? code, string? recoveryCode, CancellationToken cancellationToken) =>
        VerifyCoreAsync(userId, code, recoveryCode, cancellationToken);

    /// <inheritdoc/>
    public async Task DisableAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(userId, cancellationToken).ConfigureAwait(false);
        _ = await users.SetTwoFactorEnabledAsync(user, enabled: false).ConfigureAwait(false);
        _ = await users.RemoveAuthenticationTokenAsync(user, LoginProvider, "AuthenticatorKey").ConfigureAwait(false);
        _ = await users.RemoveAuthenticationTokenAsync(user, LoginProvider, "RecoveryCodes").ConfigureAwait(false);
        user.TwoFactorConfirmedAt = null;
        _ = await users.UpdateAsync(user).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<string>> RegenerateRecoveryCodesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(userId, cancellationToken).ConfigureAwait(false);
        var codes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount).ConfigureAwait(false);
        return [.. codes ?? []];
    }

    private async Task<IReadOnlyList<string>?> ConfirmTotpCoreAsync(Guid userId, string code, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(userId, cancellationToken).ConfigureAwait(false);
        if (!await VerifyTotpAsync(user, code).ConfigureAwait(false))
        {
            return null;
        }

        _ = await users.SetTwoFactorEnabledAsync(user, enabled: true).ConfigureAwait(false);
        user.TwoFactorConfirmedAt = clock.UtcNow;
        _ = await users.UpdateAsync(user).ConfigureAwait(false);
        var codes = await users.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount).ConfigureAwait(false);
        return [.. codes ?? []];
    }

    private async Task<bool> VerifyCoreAsync(Guid userId, string? code, string? recoveryCode, CancellationToken cancellationToken)
    {
        var user = await RequireUserAsync(userId, cancellationToken).ConfigureAwait(false);
        var totpMatches = !string.IsNullOrWhiteSpace(code) && await VerifyTotpAsync(user, code).ConfigureAwait(false);
        return totpMatches
            || (!string.IsNullOrWhiteSpace(recoveryCode)
                && (await users.RedeemTwoFactorRecoveryCodeAsync(user, recoveryCode).ConfigureAwait(false)).Succeeded);
    }

    private Task<bool> VerifyTotpAsync(ApplicationUser user, string code)
    {
        var normalized = code.Replace(" ", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal);
        return users.VerifyTwoFactorTokenAsync(user, users.Options.Tokens.AuthenticatorTokenProvider, normalized);
    }

    private async Task<ApplicationUser> RequireUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken).ConfigureAwait(false)
            ?? throw new InvalidOperationException($"The account {userId} does not exist.");
}
