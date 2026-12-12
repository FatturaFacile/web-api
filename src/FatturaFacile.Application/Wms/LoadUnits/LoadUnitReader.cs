// <copyright file="LoadUnitReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Presents load units with the summary of their bin and warehouse and their rolled-up metrics.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The bins.</param>
/// <param name="metrics">The metrics builder.</param>
public sealed class LoadUnitReader(IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, LoadUnitMetricsBuilder metrics)
{
    /// <summary>Presents the load units.</summary>
    /// <param name="units">The load units.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The load units, in the same order.</returns>
    public Task<IReadOnlyList<LoadUnitDto>> PresentAsync(IReadOnlyList<LoadUnit> units, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(units);
        return PresentCoreAsync(units, cancellationToken);
    }

    private async Task<IReadOnlyList<LoadUnitDto>> PresentCoreAsync(IReadOnlyList<LoadUnit> units, CancellationToken cancellationToken)
    {
        var warehouseIds = units.Select(u => u.WarehouseId).Distinct().ToList();
        var binIds = units.Select(u => u.BinId).OfType<Guid>().Distinct().ToList();
        var warehouseRows = warehouseIds.Count == 0
            ? []
            : await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        var binRows = binIds.Count == 0
            ? []
            : await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var warehouseById = warehouseRows.ToDictionary(w => w.Id, w => new WmsRefDto(w.Id, w.Code, w.Name));
        var binById = binRows.ToDictionary(b => b.Id, b => new LoadUnitBinDto(b.Id, b.Code, b.Barcode));
        var metricsById = await metrics.BuildAsync(units, cancellationToken).ConfigureAwait(false);
        return units.Select(u => new LoadUnitDto(
            u.Id,
            u.WarehouseId,
            u.BinId,
            u.ParentLoadUnitId,
            u.Lpn,
            u.Sscc,
            u.ContainerType,
            u.Status,
            u.TareWeightKg,
            u.MaxWeightKg,
            u.LengthCm,
            u.WidthCm,
            u.HeightCm,
            u.SealNumber,
            u.IsHazmat,
            u.Notes,
            u.SealedAt,
            u.ShippedAt,
            u.BinId is { } bin ? binById.GetValueOrDefault(bin) : null,
            warehouseById.GetValueOrDefault(u.WarehouseId),
            metricsById[u.Id],
            u.CreatedAt,
            u.UpdatedAt)).ToList();
    }
}
