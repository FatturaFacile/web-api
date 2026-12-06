// <copyright file="ITwoFactorChallengeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Keeps the pending challenges, addressed by the SHA-256 digest of the challenge token (the token itself is never
/// stored). The default implementation is in memory and therefore single node; register a shared store (cache or
/// database) for a multi-node deployment.
/// </summary>
public interface ITwoFactorChallengeStore
{
    /// <summary>
    /// Saves a challenge until it expires.
    /// </summary>
    /// <param name="tokenHash">The digest of the challenge token.</param>
    /// <param name="challenge">The challenge.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the challenge is stored.</returns>
    public Task SaveAsync(string tokenHash, TwoFactorChallenge challenge, CancellationToken cancellationToken);

    /// <summary>
    /// Finds a challenge.
    /// </summary>
    /// <param name="tokenHash">The digest of the challenge token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The challenge, or <see langword="null"/> when unknown or expired.</returns>
    public Task<TwoFactorChallenge?> FindAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>
    /// Counts a failed answer.
    /// </summary>
    /// <param name="tokenHash">The digest of the challenge token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of failed answers so far.</returns>
    public Task<int> RecordFailureAsync(string tokenHash, CancellationToken cancellationToken);

    /// <summary>
    /// Discards a challenge.
    /// </summary>
    /// <param name="tokenHash">The digest of the challenge token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the challenge is gone.</returns>
    public Task ForgetAsync(string tokenHash, CancellationToken cancellationToken);
}
