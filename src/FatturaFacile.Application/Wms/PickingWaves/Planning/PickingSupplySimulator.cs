// <copyright file="PickingSupplySimulator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.PickingWaves.Planning;

/// <summary>Works out where a preview would take its goods from, without holding any stock.</summary>
/// <param name="held">The stock already held.</param>
/// <param name="planner">The allocation planner.</param>
/// <param name="stockItems">The stock items.</param>
public sealed class PickingSupplySimulator(HeldSupplyReader held, StockAllocationPlanner planner, IRepository<StockItem> stockItems)
{
    /// <summary>Simulates the supply of the orders, in sequence.</summary>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="candidates">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The supply of every order.</returns>
    public Task<IReadOnlyList<PickPlanOrder>> SimulateAsync(Warehouse warehouse, IReadOnlyList<PickingWaveCandidate> candidates, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(candidates);
        return SimulateCoreAsync(warehouse, candidates, cancellationToken);
    }

    private async Task<IReadOnlyList<PickPlanOrder>> SimulateCoreAsync(Warehouse warehouse, IReadOnlyList<PickingWaveCandidate> candidates, CancellationToken cancellationToken)
    {
        var productIds = candidates.SelectMany(c => c.Open).Select(l => l.ProductId).Distinct().ToList();
        var items = (await stockItems.ListAsync(i => productIds.Contains(i.ProductId), cancellationToken).ConfigureAwait(false))
            .GroupBy(i => i.ProductId!.Value)
            .ToDictionary(g => g.Key, g => g.OrderBy(i => i.Id).First());
        var taken = new Dictionary<Guid, decimal>();
        var orders = new List<PickPlanOrder>(candidates.Count);
        foreach (var candidate in candidates)
        {
            var rows = (await held.ReadAsync(candidate.Order.Id, warehouse.Id, candidate.Open, cancellationToken).ConfigureAwait(false)).ToList();
            foreach (var line in candidate.Open)
            {
                if (!items.TryGetValue(line.ProductId!.Value, out var item))
                {
                    continue;
                }

                var need = PickingWaveStock.OpenQuantity(line) - rows.Where(r => r.SalesOrderItemId == line.Id).Sum(r => r.Quantity);
                foreach (var available in await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false))
                {
                    var free = decimal.Parse(available.QuantityAvailable, CultureInfo.InvariantCulture) - taken.GetValueOrDefault(available.QuantId);
                    var take = Math.Min(need, free);
                    if (take > 0m)
                    {
                        taken[available.QuantId] = taken.GetValueOrDefault(available.QuantId) + take;
                        need -= take;
                        rows.Add(new PickSupplyRow(line.Id, item.ProductId!.Value, item.Id, available.WarehouseBinId, available.LotId, take));
                    }
                }
            }

            orders.Add(new PickPlanOrder(candidate.Order.Id, rows));
        }

        return orders;
    }
}
