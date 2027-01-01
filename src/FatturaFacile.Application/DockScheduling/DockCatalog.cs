// <copyright file="DockCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Reads the loading docks (WMS dock doors and their scheduling attributes).</summary>
/// <param name="doors">The doors.</param>
/// <param name="profiles">The profiles.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class DockCatalog(IRepository<DockDoor> doors, IRepository<DockSchedulingDock> profiles, IRepository<Warehouse> warehouses)
{
    /// <summary>Reads the loading docks, optionally of one warehouse or activity state.</summary>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="isActive">The is active.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<DockUnit>> ListAsync(Guid? warehouseId, bool? isActive, CancellationToken cancellationToken)
    {
        var rows = await doors.ListAsync(
            d => (warehouseId == null || d.WarehouseId == warehouseId) && (isActive == null || d.IsActive == isActive),
            cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(d => d.Id).ToList();
        var extra = (await profiles.ListAsync(p => ids.Contains(p.DockDoorId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.DockDoorId);
        return [.. rows.OrderBy(d => d.WarehouseId).ThenBy(d => d.Code, StringComparer.Ordinal).Select(d => new DockUnit(d, extra.GetValueOrDefault(d.Id)))];
    }

    /// <summary>Reads a loading dock, or nothing when the dock door does not exist.</summary>
    /// <param name="doorId">The door id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<DockUnit?> FindAsync(Guid doorId, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(doorId, cancellationToken).ConfigureAwait(false);
        if (door is null)
        {
            return null;
        }

        var extra = await profiles.ListAsync(p => p.DockDoorId == doorId, cancellationToken).ConfigureAwait(false);
        return new DockUnit(door, extra.Count > 0 ? extra[0] : null);
    }

    /// <summary>Reads a record, refusing with 404 when it does not exist.</summary>
    /// <param name="doorId">The door id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The request is refused.</exception>
    public async Task<DockUnit> RequireAsync(Guid doorId, CancellationToken cancellationToken) =>
        await FindAsync(doorId, cancellationToken).ConfigureAwait(false) ?? throw DockErrors.NotFound("dock_not_found", "The dock does not exist.");

    /// <summary>Reads the warehouses a dock can belong to.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyList<DockWarehouseDto>> WarehousesAsync(CancellationToken cancellationToken) =>
        [.. (await warehouses.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).OrderBy(w => w.Name, StringComparer.Ordinal).Select(w => new DockWarehouseDto(w.Id, w.Name))];
}
