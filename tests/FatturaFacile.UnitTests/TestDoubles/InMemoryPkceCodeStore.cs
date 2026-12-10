// <copyright file="InMemoryPkceCodeStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Common;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A store of authorization codes that remembers the lifetime each code was saved with.
/// </summary>
public sealed class InMemoryPkceCodeStore : IPkceCodeStore
{
    public IDictionary<string, (PkceGrant Grant, TimeSpan Lifetime)> Codes { get; } = new Dictionary<string, (PkceGrant Grant, TimeSpan Lifetime)>(StringComparer.Ordinal);

    public Task SaveAsync(string codeHash, PkceGrant grant, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        Codes[codeHash] = (grant, lifetime);
        return Task.CompletedTask;
    }

    public Task<PkceGrant?> TakeAsync(string codeHash, CancellationToken cancellationToken) =>
        Task.FromResult<PkceGrant?>(Codes.Remove(codeHash, out var found) ? found.Grant : null);
}
