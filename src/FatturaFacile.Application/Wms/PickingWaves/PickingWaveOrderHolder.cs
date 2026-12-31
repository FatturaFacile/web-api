// <copyright file="PickingWaveOrderHolder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Selects the orders of a new wave, holds their stock and applies the size caps.</summary>
/// <param name="selector">The order selector.</param>
/// <param name="stockLoader">The stock loader, for the weights.</param>
/// <param name="reserver">The stock reserver.</param>
/// <param name="held">The held stock reader.</param>
/// <param name="orderItems">The sales order lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PickingWaveOrderHolder(
    PickingWaveOrderSelector selector,
    PickingWaveStockLoader stockLoader,
    SalesOrderStockReserver reserver,
    HeldSupplyReader held,
    IRepository<SalesOrderItem> orderItems,
    IUnitOfWork unitOfWork)
{
    /// <summary>Holds the orders, the most urgent first.</summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="criteria">The criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders that got stock.</returns>
    public Task<IReadOnlyList<PickingWaveHeldOrder>> HoldAsync(Warehouse warehouse, PickingWaveCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(criteria);
        return HoldCoreAsync(warehouse, criteria, cancellationToken);
    }

    private async Task<IReadOnlyList<PickingWaveHeldOrder>> HoldCoreAsync(Warehouse warehouse, PickingWaveCriteria criteria, CancellationToken cancellationToken)
    {
        var candidates = await selector.SelectAsync(criteria, cancellationToken).ConfigureAwait(false);
        var productIds = candidates.SelectMany(c => c.Open).Select(i => i.ProductId!.Value).Distinct().ToList();
        var stock = await stockLoader.LoadAsync(warehouse.Id, productIds, cancellationToken).ConfigureAwait(false);
        var taken = new List<PickingWaveHeldOrder>();
        var lines = 0;
        var weight = 0m;
        foreach (var candidate in candidates)
        {
            if (criteria.MaxOrders is { } maxOrders && taken.Count >= maxOrders)
            {
                break;
            }

            var orderWeight = candidate.Open.Sum(i => PickingWaveStock.OpenQuantity(i) * stock.UnitWeight(i.ProductId!.Value));
            if (PickingWaveCaps.Reason(criteria, (lines, weight), (candidate.Open.Count, orderWeight)) is not null)
            {
                continue;
            }

            _ = await reserver.ReserveAsync(candidate.Order, warehouse, expiresAt: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            // The reserver writes the reserved quantities on its own copies of the lines: read them again
            var lineIds = candidate.Open.Select(i => i.Id).ToList();
            var current = await orderItems.ListAsync(i => lineIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
            var supply = await held.ReadAsync(candidate.Order.Id, warehouse.Id, current, cancellationToken).ConfigureAwait(false);
            if (supply.Count > 0)
            {
                taken.Add(new PickingWaveHeldOrder(new PickPlanOrder(candidate.Order.Id, supply), orderWeight));
                lines += candidate.Open.Count;
                weight += orderWeight;
            }
        }

        return taken;
    }
}
