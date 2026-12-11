// <copyright file="LotRecallStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Reads where the stock of lots is: the bins, zones and warehouses of their quants.
/// </summary>
/// <param name="quants">The stock records.</param>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="locator">The bin locator.</param>
public sealed class LotRecallStockReader(IRepository<StockQuant> quants, IRepository<WarehouseBin> bins, IRepository<Warehouse> warehouses, BinLocator locator)
{
    /// <summary>
    /// Reads the stock on hand of lots, one entry per quant with stock.
    /// </summary>
    /// <param name="lotIds">The lots.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries, in the order of the quants.</returns>
    public Task<IReadOnlyList<LotRecallStockEntry>> StockOfLotsAsync(IReadOnlyCollection<Guid> lotIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lotIds);
        return StockCoreAsync([.. lotIds], cancellationToken);
    }

    /// <summary>
    /// Names the warehouse of bins.
    /// </summary>
    /// <param name="binIds">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse name of each bin that has a warehouse, by bin.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> WarehouseNamesAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binIds);
        return NamesCoreAsync(binIds, cancellationToken);
    }

    private async Task<IReadOnlyList<LotRecallStockEntry>> StockCoreAsync(Guid[] ids, CancellationToken cancellationToken)
    {
        var rows = (await quants.ListAsync(q => q.LotId != null && ids.Contains(q.LotId.Value) && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false))
            .OrderBy(q => q.Id)
            .ToList();
        var binIds = rows.Select(q => q.WarehouseBinId).Distinct().ToArray();
        var binById = binIds.Length == 0 ? [] : (await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id);
        var locations = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var warehouseIds = locations.Values.Select(l => l.WarehouseId).Distinct().ToArray();
        var warehouseById = warehouseIds.Length == 0 ? [] : (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        var entries = new List<LotRecallStockEntry>(rows.Count);
        foreach (var quant in rows)
        {
            var bin = binById.GetValueOrDefault(quant.WarehouseBinId);
            _ = locations.TryGetValue(quant.WarehouseBinId, out var location);
            var warehouse = location is null ? null : warehouseById.GetValueOrDefault(location.WarehouseId);
            entries.Add(new LotRecallStockEntry(
                quant.LotId!.Value,
                new LotRecallStockRowDto(
                    location?.WarehouseId,
                    warehouse?.Code,
                    warehouse?.Name,
                    quant.WarehouseBinId,
                    bin?.Barcode,
                    bin?.Code ?? bin?.Barcode,
                    location?.ZoneType,
                    quant.QuantityOnHand,
                    quant.QuantityReserved,
                    quant.QuantityOnHand - quant.QuantityReserved)));
        }

        return entries;
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        var locations = await locator.LocateAsync(binIds, cancellationToken).ConfigureAwait(false);
        var warehouseIds = locations.Values.Select(l => l.WarehouseId).Distinct().ToArray();
        var names = warehouseIds.Length == 0 ? [] : (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
        var result = new Dictionary<Guid, string>();
        foreach (var (binId, location) in locations)
        {
            if (names.TryGetValue(location.WarehouseId, out var name))
            {
                result[binId] = name;
            }
        }

        return result;
    }
}
