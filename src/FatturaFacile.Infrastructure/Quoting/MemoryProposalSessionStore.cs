// <copyright file="MemoryProposalSessionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Quoting.Portal;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Quoting;

/// <summary>
/// <see cref="IProposalSessionStore"/> over <see cref="IMemoryCache"/> (Laravel keeps the same state in the cache): the PIN
/// attempts and the sessions live in the memory of one node and only the SHA-256 of a session token is kept.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemoryProposalSessionStore(IMemoryCache cache) : IProposalSessionStore
{
    private const string AttemptsPrefix = "ff:cpq:pin-attempts:";

    private const string SessionPrefix = "ff:cpq:pin-session:";

    private const int SessionBytes = 30;

    /// <inheritdoc/>
    public Task<int> CountFailuresAsync(Guid quoteId, CancellationToken cancellationToken) =>
        Task.FromResult(cache.TryGetValue(AttemptsPrefix + quoteId, out int attempts) ? attempts : 0);

    /// <inheritdoc/>
    public Task RegisterFailureAsync(Guid quoteId, TimeSpan window, CancellationToken cancellationToken)
    {
        var attempts = cache.TryGetValue(AttemptsPrefix + quoteId, out int current) ? current : 0;
        _ = cache.Set(AttemptsPrefix + quoteId, attempts + 1, window);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task ClearFailuresAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        cache.Remove(AttemptsPrefix + quoteId);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<string> OpenSessionAsync(Guid quoteId, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        var session = Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(SessionBytes));
        _ = cache.Set(SessionKey(quoteId, session), value: true, lifetime);
        return Task.FromResult(session);
    }

    /// <inheritdoc/>
    public Task<bool> IsSessionValidAsync(Guid quoteId, string? session, CancellationToken cancellationToken) =>
        Task.FromResult(!string.IsNullOrEmpty(session) && cache.TryGetValue(SessionKey(quoteId, session), out _));

    private static string SessionKey(Guid quoteId, string session) =>
        SessionPrefix + quoteId + ":" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(session)));
}
