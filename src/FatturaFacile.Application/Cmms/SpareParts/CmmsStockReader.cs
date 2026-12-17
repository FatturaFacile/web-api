// <copyright file="CmmsStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Reads the stock on hand of catalogue products from the warehouse stock.</summary>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="locations">The warehouse bins.</param>
public sealed class CmmsStockReader(IRepository<StockItem> items, IRepository<StockQuant> quants, WarehouseLocations locations)
{
    private const int MaxBins = 100_000;

    /// <summary>Gets the stock of products, in one warehouse or in all.</summary>
    /// <param name="productIds">The products.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The quantity by product; products without stock are left out.</returns>
    public Task<IReadOnlyDictionary<Guid, decimal>> OnHandAsync(IReadOnlyList<Guid> productIds, Guid? warehouseId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        return OnHandCoreAsync(productIds, warehouseId, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, decimal>> OnHandCoreAsync(IReadOnlyList<Guid> productIds, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var linked = await items.ListAsync(x => x.ProductId != null && productIds.Contains(x.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var productByItem = linked.ToDictionary(x => x.Id, x => x.ProductId!.Value);
        var itemIds = productByItem.Keys.ToList();
        IEnumerable<StockQuant> held = await quants.ListAsync(x => itemIds.Contains(x.StockItemId), cancellationToken).ConfigureAwait(false);
        if (warehouseId is { } warehouse)
        {
            var bins = (await locations.ListAsync(warehouse, MaxBins, cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToHashSet();
            held = held.Where(x => bins.Contains(x.WarehouseBinId));
        }

        return held.GroupBy(x => productByItem[x.StockItemId]).ToDictionary(x => x.Key, x => x.Sum(q => q.QuantityOnHand));
    }
}
