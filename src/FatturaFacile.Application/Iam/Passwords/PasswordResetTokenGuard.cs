// <copyright file="PasswordResetTokenGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Resolves a password reset token presented by a client and refuses unknown, used and expired ones.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="clock">The clock.</param>
public sealed class PasswordResetTokenGuard(IRepository<PasswordResetToken> tokens, IDateTimeProvider clock)
{
    /// <summary>
    /// The error code of an unknown or already used token.
    /// </summary>
    public const string InvalidCode = "reset_token_invalid";

    /// <summary>
    /// The error code of an expired token.
    /// </summary>
    public const string ExpiredCode = "reset_token_expired";

    /// <summary>
    /// Finds the token and checks that it can still be redeemed.
    /// </summary>
    /// <param name="token">The opaque token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored token.</returns>
    /// <exception cref="BadRequestException">The token is unknown or already used (HTTP 400).</exception>
    /// <exception cref="GoneException">The token is expired (HTTP 410).</exception>
    public Task<PasswordResetToken> RequireUsableAsync(string token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(token);
        return RequireUsableCoreAsync(token, cancellationToken);
    }

    /// <summary>
    /// Marks a token returned by <see cref="RequireUsableAsync"/> as redeemed (the repository reads untracked rows, so the
    /// change is registered explicitly).
    /// </summary>
    /// <param name="token">The token to consume.</param>
    public void Consume(PasswordResetToken token)
    {
        ArgumentNullException.ThrowIfNull(token);
        token.MarkUsed(clock.UtcNow);
        tokens.Update(token);
    }

    private async Task<PasswordResetToken> RequireUsableCoreAsync(string token, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(token);
        var rows = await tokens.ListAsync(t => t.TokenHash == hash, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0 || rows[0].IsUsed())
        {
            throw new BadRequestException(InvalidCode, "The password reset link is not valid.");
        }

        var found = rows[0];
        return found.IsExpired(clock.UtcNow) ? throw new GoneException(ExpiredCode, "The password reset link has expired.") : found;
    }
}
