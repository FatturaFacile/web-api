// <copyright file="InMemoryChallengeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Challenge;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A dictionary-backed <see cref="ITwoFactorChallengeStore"/> that counts the failed answers per challenge.
/// </summary>
public sealed class InMemoryChallengeStore : ITwoFactorChallengeStore
{
    private readonly Dictionary<string, int> _failures = [];

    public IDictionary<string, TwoFactorChallenge> Saved { get; } = new Dictionary<string, TwoFactorChallenge>();

    public Task SaveAsync(string tokenHash, TwoFactorChallenge challenge, CancellationToken cancellationToken)
    {
        Saved[tokenHash] = challenge;
        return Task.CompletedTask;
    }

    public Task<TwoFactorChallenge?> FindAsync(string tokenHash, CancellationToken cancellationToken) =>
        Task.FromResult(Saved.TryGetValue(tokenHash, out var challenge) ? challenge : null);

    public Task<int> RecordFailureAsync(string tokenHash, CancellationToken cancellationToken)
    {
        _failures[tokenHash] = _failures.GetValueOrDefault(tokenHash) + 1;
        return Task.FromResult(_failures[tokenHash]);
    }

    public Task ForgetAsync(string tokenHash, CancellationToken cancellationToken)
    {
        _ = Saved.Remove(tokenHash);
        return Task.CompletedTask;
    }
}
