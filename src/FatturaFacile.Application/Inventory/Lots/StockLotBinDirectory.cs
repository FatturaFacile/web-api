// <copyright file="StockLotBinDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Resolves bins to the data a lot shows about them: code, barcode and warehouse.
/// </summary>
/// <param name="bins">The bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="locator">The bin locator.</param>
public sealed class StockLotBinDirectory(IRepository<WarehouseBin> bins, IRepository<Warehouse> warehouses, BinLocator locator)
{
    /// <summary>
    /// Describes bins.
    /// </summary>
    /// <param name="binIds">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description of each bin that exists, by bin.</returns>
    public Task<IReadOnlyDictionary<Guid, StockLotBinInfo>> DescribeAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(binIds);
        return DescribeCoreAsync(binIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, StockLotBinInfo>> DescribeCoreAsync(IReadOnlyCollection<Guid> binIds, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, StockLotBinInfo>();
        if (binIds.Count == 0)
        {
            return result;
        }

        var ids = binIds.ToArray();
        var binRows = await bins.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var locations = await locator.LocateAsync(ids, cancellationToken).ConfigureAwait(false);
        var warehouseIds = locations.Values.Select(l => l.WarehouseId).Distinct().ToArray();
        var names = warehouseIds.Length == 0
            ? []
            : (await warehouses.ListAsync(w => warehouseIds.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id, w => w.Name);
        foreach (var bin in binRows)
        {
            Guid? warehouseId = locations.TryGetValue(bin.Id, out var location) ? location.WarehouseId : null;
            string? warehouseName = null;
            if (warehouseId is { } known)
            {
                warehouseName = names.GetValueOrDefault(known);
            }

            result[bin.Id] = new StockLotBinInfo(bin.Barcode, bin.Code, warehouseId, warehouseName);
        }

        return result;
    }
}
