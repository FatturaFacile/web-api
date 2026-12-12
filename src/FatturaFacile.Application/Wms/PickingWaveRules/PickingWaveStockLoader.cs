// <copyright file="PickingWaveStockLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Loads the free stock of the products of a simulated wave: on hand minus reserved, in the bins of the warehouse that are not locked and
/// not in quarantine.
/// </summary>
/// <param name="stockItems">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="bins">The bins.</param>
/// <param name="locator">The bin locator.</param>
public sealed class PickingWaveStockLoader(IRepository<StockItem> stockItems, IRepository<StockQuant> quants, IRepository<WarehouseBin> bins, BinLocator locator)
{
    private const string QuarantineBinType = "quarantine";

    /// <summary>Loads the stock.</summary>
    /// <param name="warehouseId">The warehouse the wave picks from.</param>
    /// <param name="productIds">The products of the candidate orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock.</returns>
    public Task<PickingWaveStock> LoadAsync(Guid warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        return LoadCoreAsync(warehouseId, productIds, cancellationToken);
    }

    private async Task<PickingWaveStock> LoadCoreAsync(Guid warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        var wanted = productIds.Cast<Guid?>().ToList();
        var items = wanted.Count == 0
            ? []
            : await stockItems.ListAsync(i => wanted.Contains(i.ProductId), cancellationToken).ConfigureAwait(false);
        var byProduct = items
            .Where(i => i.ProductId is not null)
            .GroupBy(i => i.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.First());
        return new PickingWaveStock(byProduct, await FreeAsync(warehouseId, items, cancellationToken).ConfigureAwait(false));
    }

    private async Task<Dictionary<Guid, decimal>> FreeAsync(Guid warehouseId, IReadOnlyList<StockItem> items, CancellationToken cancellationToken)
    {
        var free = new Dictionary<Guid, decimal>();
        if (items.Count == 0)
        {
            return free;
        }

        var itemIds = items.Select(i => i.Id).ToArray();
        var warehouseBins = (await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false)).ToArray();
        var usable = warehouseBins.Length == 0
            ? []
            : (await bins.ListAsync(b => warehouseBins.Contains(b.Id), cancellationToken).ConfigureAwait(false))
                .Where(b => !b.IsLocked && !string.Equals(b.BinType, QuarantineBinType, StringComparison.Ordinal))
                .Select(b => b.Id)
                .ToHashSet();
        var rows = await quants.ListAsync(q => itemIds.Contains(q.StockItemId) && q.QuantityOnHand > 0m, cancellationToken).ConfigureAwait(false);
        foreach (var quant in rows.Where(q => usable.Contains(q.WarehouseBinId)))
        {
            free[quant.StockItemId] = free.GetValueOrDefault(quant.StockItemId) + quant.QuantityOnHand - quant.QuantityReserved;
        }

        return free;
    }
}
