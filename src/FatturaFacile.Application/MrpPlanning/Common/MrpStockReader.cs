// <copyright file="MrpStockReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Reads the stock position and the catalog product of the planned items.</summary>
/// <param name="stockItems">The stock items.</param>
/// <param name="quants">The stock quantities.</param>
/// <param name="reservations">The reservations.</param>
public sealed class MrpStockReader(
    IRepository<StockItem> stockItems,
    IRepository<StockQuant> quants,
    IRepository<StockReservation> reservations)
{
    private const string ProductionLineReservation = "mfg_production_order_line";

    /// <summary>Reads on hand, reserved stock and product links.</summary>
    /// <param name="items">The planned items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position per item and the item of each product.</returns>
    public Task<(IReadOnlyDictionary<Guid, (decimal OnHand, decimal Allocated)> Position, IReadOnlyDictionary<Guid, Guid> Products)> ReadAsync(IReadOnlyList<ManufacturingItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ReadCoreAsync(items, cancellationToken);
    }

    private async Task<(IReadOnlyDictionary<Guid, (decimal OnHand, decimal Allocated)> Position, IReadOnlyDictionary<Guid, Guid> Products)> ReadCoreAsync(IReadOnlyList<ManufacturingItem> items, CancellationToken cancellationToken)
    {
        var ids = items.Where(i => i.StockItemId is not null).Select(i => i.StockItemId!.Value).Distinct().ToList();
        var linked = (await stockItems.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var onHand = (await quants.ListAsync(q => ids.Contains(q.StockItemId), cancellationToken).ConfigureAwait(false))
            .GroupBy(q => q.StockItemId).ToDictionary(g => g.Key, g => g.Sum(q => q.QuantityOnHand));
        var held = (await reservations.ListAsync(r => ids.Contains(r.StockItemId) && r.Status == StockReservation.Active, cancellationToken).ConfigureAwait(false))
            .Where(r => !string.Equals(r.ReservedForType, ProductionLineReservation, StringComparison.Ordinal))
            .GroupBy(r => r.StockItemId).ToDictionary(g => g.Key, g => g.Sum(r => r.Quantity));
        var position = new Dictionary<Guid, (decimal OnHand, decimal Allocated)>();
        var products = new Dictionary<Guid, Guid>();
        foreach (var item in items)
        {
            var product = item.ProductId;
            if (item.StockItemId is { } stockId)
            {
                position[item.Id] = (onHand.GetValueOrDefault(stockId), held.GetValueOrDefault(stockId));
                product ??= linked.GetValueOrDefault(stockId)?.ProductId;
            }

            if (product is { } value)
            {
                products[value] = item.Id;
            }
        }

        return (position, products);
    }
}
