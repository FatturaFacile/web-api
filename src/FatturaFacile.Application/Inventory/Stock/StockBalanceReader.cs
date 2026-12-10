// <copyright file="StockBalanceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Stock;

/// <summary>
/// Reads the stock per bin, item and lot, now or at a past moment (the legacy "StockBalanceAtDateService"): the current quants
/// rolled back by the movements executed after that moment.
/// </summary>
/// <param name="quants">The stock quants.</param>
/// <param name="movements">The stock movements.</param>
public sealed class StockBalanceReader(IRepository<StockQuant> quants, IRepository<StockMovement> movements)
{
    /// <summary>
    /// Reads the balances.
    /// </summary>
    /// <param name="asOf">The moment to read the stock at, or <see langword="null"/> for the current stock.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances (bins, items and lots without any quantity left out).</returns>
    public async Task<IReadOnlyList<StockBalance>> ReadAsync(DateTime? asOf, CancellationToken cancellationToken)
    {
        var buckets = new Dictionary<(Guid Bin, Guid Item, Guid? Lot), decimal>();
        foreach (var quant in await quants.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false))
        {
            Add(buckets, quant.WarehouseBinId, quant.StockItemId, quant.LotId, quant.QuantityOnHand);
        }

        if (asOf is { } moment)
        {
            var later = await movements.ListAsync(m => m.StockItemId != null && m.ExecutedAt > moment, cancellationToken).ConfigureAwait(false);
            foreach (var movement in later)
            {
                var item = movement.StockItemId!.Value;
                if (movement.DestinationLocationId is { } destination)
                {
                    Add(buckets, destination, item, movement.LotId, -movement.Quantity);
                }

                if (movement.SourceLocationId is { } source)
                {
                    Add(buckets, source, item, movement.LotId, movement.Quantity);
                }
            }
        }

        return [.. buckets.Select(b => new StockBalance(b.Key.Bin, b.Key.Item, b.Key.Lot, b.Value))];
    }

    private static void Add(Dictionary<(Guid Bin, Guid Item, Guid? Lot), decimal> buckets, Guid bin, Guid item, Guid? lot, decimal quantity)
    {
        var key = (bin, item, lot);
        buckets[key] = buckets.GetValueOrDefault(key) + quantity;
    }
}
