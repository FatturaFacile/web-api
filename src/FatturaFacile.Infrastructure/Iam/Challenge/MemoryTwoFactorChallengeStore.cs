// <copyright file="MemoryTwoFactorChallengeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Challenge;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Iam.Challenge;

/// <summary>
/// <see cref="ITwoFactorChallengeStore"/> over <see cref="IMemoryCache"/>. The challenges live in the memory of one
/// node and are lost on restart (the user signs in again): register a shared store for a multi-node deployment.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemoryTwoFactorChallengeStore(IMemoryCache cache) : ITwoFactorChallengeStore
{
    private const string KeyPrefix = "ff:2fa-challenge:";

    /// <inheritdoc/>
    public Task SaveAsync(string tokenHash, TwoFactorChallenge challenge, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        ArgumentNullException.ThrowIfNull(challenge);
        _ = cache.Set(KeyPrefix + tokenHash, new ChallengeState(challenge), new DateTimeOffset(DateTime.SpecifyKind(challenge.ExpiresAt, DateTimeKind.Utc)));
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<TwoFactorChallenge?> FindAsync(string tokenHash, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        return Task.FromResult(cache.TryGetValue(KeyPrefix + tokenHash, out ChallengeState? state) ? state?.Challenge : null);
    }

    /// <inheritdoc/>
    public Task<int> RecordFailureAsync(string tokenHash, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        return Task.FromResult(cache.TryGetValue(KeyPrefix + tokenHash, out ChallengeState? state) && state is not null ? state.RecordFailure() : int.MaxValue);
    }

    /// <inheritdoc/>
    public Task ForgetAsync(string tokenHash, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenHash);
        cache.Remove(KeyPrefix + tokenHash);
        return Task.CompletedTask;
    }
}
