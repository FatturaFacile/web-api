// <copyright file="DockDoorReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// Presents dock doors with the summary of their warehouse.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
public sealed class DockDoorReader(IRepository<Warehouse> warehouses)
{
    /// <summary>Presents the doors.</summary>
    /// <param name="doors">The doors.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The doors, in the same order.</returns>
    public Task<IReadOnlyList<DockDoorDto>> PresentAsync(IReadOnlyList<DockDoor> doors, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(doors);
        return PresentCoreAsync(doors, cancellationToken);
    }

    private async Task<IReadOnlyList<DockDoorDto>> PresentCoreAsync(IReadOnlyList<DockDoor> doors, CancellationToken cancellationToken)
    {
        var ids = doors.Select(d => d.WarehouseId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        return [.. doors.Select(d => new DockDoorDto(d.Id, d.WarehouseId, d.Code, d.Name, d.Direction, d.IsActive, d.Notes, byId.GetValueOrDefault(d.WarehouseId), d.CreatedAt, d.UpdatedAt))];
    }
}
