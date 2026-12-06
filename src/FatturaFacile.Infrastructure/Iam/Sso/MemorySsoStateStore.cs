// <copyright file="MemorySsoStateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Sso;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Iam.Sso;

/// <summary>
/// <see cref="ISsoStateStore"/> in process memory (single node). Replace it with a shared store to run several nodes.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemorySsoStateStore(IMemoryCache cache) : ISsoStateStore
{
    private const string Prefix = "sso-state:";

    /// <inheritdoc/>
    public Task SaveAsync(string key, SsoLoginState state, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(state);
        _ = cache.Set(Prefix + key, state, lifetime);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<SsoLoginState?> TakeAsync(string key, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(key);
        var found = cache.TryGetValue(Prefix + key, out SsoLoginState? state);
        if (found)
        {
            cache.Remove(Prefix + key);
        }

        return Task.FromResult(found ? state : null);
    }
}
