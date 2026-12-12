// <copyright file="LoadUnitCountsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Overview;

/// <summary>
/// Counts the load units of the overview by status (Laravel "EnterpriseOverviewService::counts" and the staged units).
/// </summary>
/// <param name="units">The load units.</param>
/// <param name="executor">The query executor.</param>
public sealed class LoadUnitCountsReader(IRepository<LoadUnit> units, IQueryExecutor executor)
{
    /// <summary>Counts the units of a warehouse by status.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts per status.</returns>
    public async Task<LoadUnitCountsDto> ReadAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var query = units.Query();
        if (warehouseId is { } id)
        {
            query = query.Where(u => u.WarehouseId == id);
        }

        var rows = await executor.ToListAsync(
            query.GroupBy(u => u.Status).Select(g => new LoadUnitStatusCount(g.Key, g.Count())),
            cancellationToken).ConfigureAwait(false);
        int Of(string status) => rows.Where(r => string.Equals(r.Status, status, StringComparison.Ordinal)).Sum(r => r.Total);
        return new LoadUnitCountsDto(
            Of(WmsLoadUnitStatuses.Created),
            Of(WmsLoadUnitStatuses.Open),
            Of(WmsLoadUnitStatuses.Sealed),
            Of(WmsLoadUnitStatuses.Stored),
            Of(WmsLoadUnitStatuses.InTransit),
            Of(WmsLoadUnitStatuses.Staged),
            Of(WmsLoadUnitStatuses.Shipped),
            Of(WmsLoadUnitStatuses.Consumed),
            Of(WmsLoadUnitStatuses.Damaged));
    }

    /// <summary>Counts the top level units staged for loading.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The staged units that are not nested in another unit.</returns>
    public Task<int> CountStagedAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        warehouseId is { } id
            ? units.CountAsync(u => u.Status == WmsLoadUnitStatuses.Staged && u.ParentLoadUnitId == null && u.WarehouseId == id, cancellationToken)
            : units.CountAsync(u => u.Status == WmsLoadUnitStatuses.Staged && u.ParentLoadUnitId == null, cancellationToken);
}
