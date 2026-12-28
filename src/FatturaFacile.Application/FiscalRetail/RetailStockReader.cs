// <copyright file="RetailStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the stock and the holds of the channels. Quarantine and transit zones of a warehouse are not sellable.</summary>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="locations">The bins of a warehouse.</param>
/// <param name="shortfalls">The goods sold beyond the stock.</param>
/// <param name="reservations">The holds.</param>
/// <param name="clock">The clock.</param>
public sealed class RetailStockReader(
    IRepository<StockItem> items,
    IRepository<StockQuant> quants,
    WarehouseLocations locations,
    IRepository<PosStockShortfall> shortfalls,
    IRepository<RetailStockReservation> reservations,
    IDateTimeProvider clock)
{
    private const int MaxBins = 100_000;

    /// <summary>Gets the stock by product.</summary>
    /// <param name="warehouseId">The warehouse; all when empty.</param>
    /// <param name="productIds">The products; all when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The levels of the products that have stock rows or shortfalls.</returns>
    public async Task<IReadOnlyDictionary<Guid, RetailStockLevel>> LevelsAsync(Guid? warehouseId, IReadOnlyCollection<Guid>? productIds, CancellationToken cancellationToken)
    {
        var stockItems = productIds is null
            ? await items.ListAsync(i => i.ProductId != null, cancellationToken).ConfigureAwait(false)
            : await items.ListAsync(i => i.ProductId != null && productIds.Contains(i.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var productByItem = stockItems.ToDictionary(i => i.Id, i => i.ProductId!.Value);
        var itemIds = productByItem.Keys.ToArray();
        IEnumerable<StockQuant> rows = await quants.ListAsync(q => itemIds.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false);
        if (warehouseId is { } warehouse)
        {
            var bins = (await locations.ListAsync(warehouse, MaxBins, cancellationToken).ConfigureAwait(false))
                .Where(l => l.ZoneType is not "quarantine" and not "transit")
                .Select(l => l.Id)
                .ToHashSet();
            rows = rows.Where(q => bins.Contains(q.WarehouseBinId));
        }

        var levels = rows
            .GroupBy(q => productByItem[q.StockItemId])
            .ToDictionary(g => g.Key, g => new RetailStockLevel(g.Sum(q => q.QuantityOnHand), g.Sum(q => q.QuantityReserved), 0m));
        var open = await shortfalls.ListAsync(s => s.OpenQuantity > 0m, cancellationToken).ConfigureAwait(false);
        var wanted = productIds?.ToHashSet();
        foreach (var missing in open.Where(s => (warehouseId ?? s.WarehouseId) == s.WarehouseId && wanted?.Contains(s.ProductId) != false))
        {
            var level = levels.GetValueOrDefault(missing.ProductId) ?? new RetailStockLevel(0m, 0m, 0m);
            levels[missing.ProductId] = level with { Shortfall = level.Shortfall + missing.OpenQuantity };
        }

        return levels;
    }

    /// <summary>
    /// Gets the holds that still count. A hold without warehouse counts against every warehouse, so one unit is never promised twice.
    /// </summary>
    /// <param name="warehouseId">The warehouse; all when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holds.</returns>
    public Task<IReadOnlyList<RetailStockReservation>> HoldsAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        Expression<Func<RetailStockReservation, bool>> live = warehouseId is { } warehouse
            ? r => r.Status == RetailStockReservationStatuses.Active && (r.ExpiresAt ?? DateTime.MaxValue) > now && (r.WarehouseId ?? warehouse) == warehouse
            : r => r.Status == RetailStockReservationStatuses.Active && (r.ExpiresAt ?? DateTime.MaxValue) > now;
        return reservations.ListAsync(live, cancellationToken);
    }

    /// <summary>Gets what can still be sold by product.</summary>
    /// <param name="warehouseId">The warehouse; all when empty.</param>
    /// <param name="productIds">The products.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sellable quantity of every product asked for.</returns>
    public Task<IDictionary<Guid, decimal>> SellableAsync(Guid? warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        return SellableCoreAsync(warehouseId, productIds, cancellationToken);
    }

    private async Task<IDictionary<Guid, decimal>> SellableCoreAsync(Guid? warehouseId, IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        var levels = await LevelsAsync(warehouseId, productIds, cancellationToken).ConfigureAwait(false);
        var held = (await HoldsAsync(warehouseId, cancellationToken).ConfigureAwait(false)).ToLookup(r => r.ProductId, r => r.Quantity);
        return productIds.Distinct().ToDictionary(id => id, id => Math.Max(0m, (levels.GetValueOrDefault(id)?.Available ?? 0m) - held[id].Sum()));
    }
}
