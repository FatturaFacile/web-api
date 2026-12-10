// <copyright file="MemoryWebhookClaimStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ecommerce.Common;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Ecommerce;

/// <summary>
/// Single-node webhook claim store backed by the memory cache; a clustered deployment replaces it with a shared store.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemoryWebhookClaimStore(IMemoryCache cache) : IWebhookClaimStore
{
    private const string KeyPrefix = "ecommerce-webhook:";

    private readonly Lock _gate = new();

    /// <inheritdoc/>
    public bool TryClaim(string key, TimeSpan timeToLive)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        var cacheKey = KeyPrefix + key;
        lock (_gate)
        {
            if (cache.TryGetValue(cacheKey, out _))
            {
                return false;
            }

            _ = cache.Set(cacheKey, value: true, timeToLive);
            return true;
        }
    }

    /// <inheritdoc/>
    public void Release(string key)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        cache.Remove(KeyPrefix + key);
    }
}
