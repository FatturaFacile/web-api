// <copyright file="DockBaysReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Reads the dock doors of the dashboard (Laravel "WmsDashboardService::dockBays" and "dockUtilization"). Dock appointments are a later
/// slice, so an active door is free, an inactive one is blocked, and nothing is booked yet.
/// </summary>
/// <param name="doors">The dock doors.</param>
public sealed class DockBaysReader(IRepository<DockDoor> doors)
{
    private const string FreeStatus = "free";
    private const string BlockedStatus = "blocked";

    /// <summary>Presents the state of the doors.</summary>
    /// <param name="rows">The doors.</param>
    /// <returns>The state and the totals.</returns>
    public static DockBaysDto Present(IReadOnlyList<DockDoor> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var bays = rows
            .Select(d => new DockBayDto(d.Id, d.Code, d.Name, d.WarehouseId, d.Direction, d.IsActive ? FreeStatus : BlockedStatus, Current: null, Next: null))
            .ToList();
        var free = bays.Count(b => string.Equals(b.Status, FreeStatus, StringComparison.Ordinal));
        return new DockBaysDto(new DockBayTotalsDto(free, Occupied: 0, bays.Count - free, bays.Count), bays);
    }

    /// <summary>Presents the utilization of the active doors: nothing is booked until dock appointments exist.</summary>
    /// <param name="rows">The doors.</param>
    /// <returns>The utilization.</returns>
    public static DockUtilizationDto PresentUtilization(IReadOnlyList<DockDoor> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var zero = DashboardFormat.TwoDecimals(0m);
        return new DockUtilizationDto(zero, [.. rows.Where(d => d.IsActive).Select(d => new DockUtilizationRowDto(d.Id, d.Code, d.Name, zero, zero))]);
    }

    /// <summary>Reads the doors.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The doors of the warehouse, by code.</returns>
    public Task<IReadOnlyList<DockDoor>> ReadAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        ReadCoreAsync(warehouseId, cancellationToken);

    private async Task<IReadOnlyList<DockDoor>> ReadCoreAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        [.. (await doors.ListAsync(d => warehouseId == null || d.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false)).OrderBy(d => d.Code, StringComparer.Ordinal)];
}
