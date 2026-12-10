// <copyright file="MemoryPkceCodeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Mobile;

/// <summary>
/// <see cref="IPkceCodeStore"/> over <see cref="IMemoryCache"/>. The codes live a couple of minutes in the memory of one node
/// and are lost on restart (the app starts the flow again): register a shared store for a multi-node deployment.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemoryPkceCodeStore(IMemoryCache cache) : IPkceCodeStore
{
    private const string KeyPrefix = "ff:mobile-pkce:";

    /// <inheritdoc/>
    public Task SaveAsync(string codeHash, PkceGrant grant, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codeHash);
        ArgumentNullException.ThrowIfNull(grant);
        _ = cache.Set(KeyPrefix + codeHash, grant, lifetime);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<PkceGrant?> TakeAsync(string codeHash, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codeHash);
        var key = KeyPrefix + codeHash;
        var found = cache.TryGetValue(key, out PkceGrant? grant);
        if (found)
        {
            cache.Remove(key);
        }

        return Task.FromResult(grant);
    }
}
