// <copyright file="PickStopSequencer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Puts the stops of a pick list in walking order: loads the place of every bin and applies the <see cref="PickRouteOptimizer"/>.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
public sealed class PickStopSequencer(IRepository<WarehouseBin> bins, BinLocator locator)
{
    /// <summary>
    /// Orders the stops.
    /// </summary>
    /// <param name="stops">The stops.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stops in walking order.</returns>
    public Task<IReadOnlyList<PickStop>> SequenceAsync(IReadOnlyList<PickStop> stops, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(stops);
        return SequenceCoreAsync(stops, cancellationToken);
    }

    private async Task<IReadOnlyList<PickStop>> SequenceCoreAsync(IReadOnlyList<PickStop> stops, CancellationToken cancellationToken)
    {
        var binIds = stops.Select(s => s.WarehouseBinId).Distinct().ToArray();
        var locations = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var binRows = (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        return PickRouteOptimizer.Sequence(stops, locations, binRows);
    }
}
