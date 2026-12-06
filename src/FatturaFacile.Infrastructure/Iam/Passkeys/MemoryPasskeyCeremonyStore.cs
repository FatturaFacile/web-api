// <copyright file="MemoryPasskeyCeremonyStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Iam.Passkeys;
using Microsoft.Extensions.Caching.Memory;

namespace FatturaFacile.Infrastructure.Iam.Passkeys;

/// <summary>
/// <see cref="IPasskeyCeremonyStore"/> over the in-process memory cache. It is correct on a single node only: a
/// multi-node deployment must register a distributed implementation before this default.
/// </summary>
/// <param name="cache">The memory cache.</param>
public sealed class MemoryPasskeyCeremonyStore(IMemoryCache cache) : IPasskeyCeremonyStore
{
    /// <inheritdoc/>
    public Task SaveAsync(Guid ceremonyId, string payload, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        _ = cache.Set(KeyOf(ceremonyId), payload, lifetime);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<string?> TakeAsync(Guid ceremonyId, CancellationToken cancellationToken)
    {
        var key = KeyOf(ceremonyId);
        var found = cache.TryGetValue(key, out string? payload);
        cache.Remove(key);
        return Task.FromResult(found ? payload : null);
    }

    private static string KeyOf(Guid ceremonyId) =>
        "passkey-ceremony:" + ceremonyId.ToString("N", CultureInfo.InvariantCulture);
}
