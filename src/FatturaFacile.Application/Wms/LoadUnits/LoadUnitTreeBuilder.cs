// <copyright file="LoadUnitTreeBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Builds the content tree of a load unit (Laravel "LoadUnitService::tree").
/// </summary>
/// <param name="units">The units.</param>
/// <param name="lines">The lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="lots">The lots.</param>
/// <param name="bins">The bins.</param>
/// <param name="metrics">The rolled up figures.</param>
public sealed class LoadUnitTreeBuilder(
    IRepository<LoadUnit> units,
    IRepository<LoadUnitItem> lines,
    IRepository<StockItem> items,
    IRepository<StockLot> lots,
    IRepository<WarehouseBin> bins,
    LoadUnitMetricsBuilder metrics)
{
    /// <summary>Builds the tree under a unit.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    public Task<LoadUnitTreeDto> BuildAsync(LoadUnit unit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(unit);
        return BuildCoreAsync(unit, [], cancellationToken);
    }

    private async Task<LoadUnitTreeDto> BuildCoreAsync(LoadUnit unit, HashSet<Guid> seen, CancellationToken cancellationToken)
    {
        _ = seen.Add(unit.Id);
        var unitId = unit.Id;
        var rows = await lines.ListAsync(l => l.LoadUnitId == unitId, cancellationToken).ConfigureAwait(false);
        var itemIds = rows.Select(l => l.StockItemId).Distinct().ToList();
        var lotIds = rows.Select(l => l.LotId).OfType<Guid>().Distinct().ToList();
        var itemById = itemIds.Count == 0
            ? []
            : (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var lotById = lotIds.Count == 0
            ? []
            : (await lots.ListAsync(l => lotIds.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        LoadUnitBinDto? bin = null;
        if (unit.BinId is { } binId && await bins.GetByIdAsync(binId, cancellationToken).ConfigureAwait(false) is { } row)
        {
            bin = new LoadUnitBinDto(row.Id, row.Code, row.Barcode);
        }

        var rolled = await metrics.BuildAsync([unit], cancellationToken).ConfigureAwait(false);
        var children = new List<LoadUnitTreeDto>();
        var nested = await units.ListAsync(u => u.ParentLoadUnitId == unitId, cancellationToken).ConfigureAwait(false);
        foreach (var child in nested.Where(c => !seen.Contains(c.Id)).OrderBy(c => c.Lpn, StringComparer.Ordinal))
        {
            children.Add(await BuildCoreAsync(child, seen, cancellationToken).ConfigureAwait(false));
        }

        var content = rows.Select(l => new LoadUnitContentDto(
            l.StockItemId,
            itemById.GetValueOrDefault(l.StockItemId)?.Sku,
            itemById.GetValueOrDefault(l.StockItemId)?.Name,
            l.LotId,
            l.LotId is { } lot ? lotById.GetValueOrDefault(lot)?.LotNumber : null,
            l.Quantity)).ToList();
        return new LoadUnitTreeDto(unit.Id, unit.Lpn, unit.Sscc, unit.ContainerType, unit.Status, bin, rolled[unit.Id], content, children);
    }
}
