// <copyright file="VlmTrayDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.Vlm;

/// <summary>
/// Finds the code and the warehouse zone of bins (bin, rack, aisle, zone); the code of a bin is the tray code the lift gateway knows.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="racks">The racks.</param>
/// <param name="aisles">The aisles.</param>
public sealed class VlmTrayDirectory(IRepository<WarehouseBin> bins, IRepository<WarehouseRack> racks, IRepository<WarehouseAisle> aisles)
{
    /// <summary>Finds the trays of bins.</summary>
    /// <param name="binIds">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The code and the zone of each bin that stands in a zone.</returns>
    public Task<IReadOnlyDictionary<Guid, (string Code, Guid ZoneId)>> TraysAsync(IReadOnlyList<Guid> binIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binIds);
        return TraysCoreAsync(binIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, (string Code, Guid ZoneId)>> TraysCoreAsync(IReadOnlyList<Guid> binIds, CancellationToken cancellationToken)
    {
        var binRows = await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var rackIds = binRows.Select(b => b.WarehouseRackId).Distinct().ToList();
        var rackRows = rackIds.Count == 0 ? [] : await racks.ListAsync(r => rackIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var aisleIds = rackRows.Select(r => r.WarehouseAisleId).Distinct().ToList();
        var aisleRows = aisleIds.Count == 0 ? [] : await aisles.ListAsync(a => aisleIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var aisleOfRack = rackRows.ToDictionary(r => r.Id, r => r.WarehouseAisleId);
        var zoneOfAisle = aisleRows.ToDictionary(a => a.Id, a => a.WarehouseZoneId);
        var trays = new Dictionary<Guid, (string Code, Guid ZoneId)>();
        foreach (var bin in binRows)
        {
            if (aisleOfRack.TryGetValue(bin.WarehouseRackId, out var aisle) && zoneOfAisle.TryGetValue(aisle, out var zone))
            {
                trays[bin.Id] = (bin.Code, zone);
            }
        }

        return trays;
    }
}
