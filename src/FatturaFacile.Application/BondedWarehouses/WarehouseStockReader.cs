// <copyright file="WarehouseStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Physical stock on hand of a warehouse by product.
/// </summary>
/// <param name="quants">The quants.</param>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins with their warehouse.</param>
/// <param name="executor">The query executor.</param>
public sealed class WarehouseStockReader(
    IRepository<StockQuant> quants,
    IRepository<StockItem> items,
    BinZoneReader bins,
    IQueryExecutor executor)
{
    /// <summary>Sums the quantity on hand of each product of a warehouse.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The quantity by product.</returns>
    public async Task<IReadOnlyDictionary<Guid, decimal>> OnHandAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var query =
            from quant in quants.Query()
            join bin in bins.Rows() on quant.WarehouseBinId equals bin.BinId
            join item in items.Query() on quant.StockItemId equals item.Id
            where bin.WarehouseId == warehouseId && item.ProductId != null
            select new { ProductId = item.ProductId!.Value, quant.QuantityOnHand };

        // Decimals are summed in memory: SQLite cannot aggregate them.
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return rows.GroupBy(r => r.ProductId).ToDictionary(g => g.Key, g => g.Sum(r => r.QuantityOnHand));
    }
}
