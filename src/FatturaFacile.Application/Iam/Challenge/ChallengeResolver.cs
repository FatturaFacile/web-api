// <copyright file="ChallengeResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Resolves a presented challenge token into its pending challenge.
/// </summary>
/// <param name="store">The challenge store.</param>
/// <param name="clock">The clock.</param>
public sealed class ChallengeResolver(ITwoFactorChallengeStore store, IDateTimeProvider clock)
{
    /// <summary>The validity of a challenge.</summary>
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Finds the challenge of a token.
    /// </summary>
    /// <param name="token">The challenge token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The challenge.</returns>
    /// <exception cref="RequestValidationException">The token is unknown or expired (field "challenge_token").</exception>
    public Task<ResolvedChallenge> RequireAsync(string token, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(token);
        return RequireCoreAsync(token, cancellationToken);
    }

    private async Task<ResolvedChallenge> RequireCoreAsync(string token, CancellationToken cancellationToken)
    {
        var hash = OpaqueToken.Hash(token);
        var challenge = await store.FindAsync(hash, cancellationToken).ConfigureAwait(false);
        return challenge is null || challenge.ExpiresAt <= clock.UtcNow
            ? throw RequestValidationException.ForField("challenge_token", "The challenge is invalid or has expired. Sign in again.")
            : new ResolvedChallenge(hash, challenge);
    }
}
