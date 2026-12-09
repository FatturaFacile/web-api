// <copyright file="FakePpeSerialRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The serial codes of the items plus the ones of items deleted long ago.
/// </summary>
/// <param name="assets">The items.</param>
public sealed class FakePpeSerialRegistry(InMemoryRepository<PpeAsset> assets) : IPpeSerialRegistry
{
    public IList<string> Retired { get; } = [];

    public Task<IReadOnlyList<string>> StartingWithAsync(string start, CancellationToken cancellationToken)
    {
        IReadOnlyList<string> serials = [.. assets.Items.Select(a => a.SerialCode).Concat(Retired).Where(s => s.StartsWith(start, StringComparison.Ordinal))];
        return Task.FromResult(serials);
    }
}
