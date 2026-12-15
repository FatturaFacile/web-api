// <copyright file="PickBinReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>Reads the positions of bins for the routing.</summary>
/// <param name="bins">The bins.</param>
/// <param name="locator">The location tree.</param>
public sealed class PickBinReader(IRepository<WarehouseBin> bins, BinLocator locator)
{
    /// <summary>Reads bins.</summary>
    /// <param name="binIds">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bins that exist, by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, PickBin>> ReadAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binIds);
        return ReadCoreAsync(binIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, PickBin>> ReadCoreAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        var ids = binIds.Distinct().ToList();
        var located = await locator.LocateAsync(ids, cancellationToken).ConfigureAwait(false);
        var rows = ids.Count == 0 ? [] : await bins.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        return rows.Where(b => located.ContainsKey(b.Id)).ToDictionary(
            b => b.Id,
            b => new PickBin(
                b.Id,
                b.Code,
                b.Barcode,
                located[b.Id].ZoneId,
                located[b.Id].ZoneCode,
                located[b.Id].AisleCode,
                b.PickSequence,
                (double?)b.CoordX,
                (double?)b.CoordY,
                (double?)b.CoordZ));
    }
}
