// <copyright file="IWebhookClaimStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// Remembers the webhook deliveries that were accepted, to refuse a replay. The default implementation is in memory.
/// </summary>
public interface IWebhookClaimStore
{
    /// <summary>Claims a key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="timeToLive">How long the claim is remembered.</param>
    /// <returns><see langword="true"/> when the key was free.</returns>
    public bool TryClaim(string key, TimeSpan timeToLive);

    /// <summary>Forgets a claim.</summary>
    /// <param name="key">The key.</param>
    public void Release(string key);
}
