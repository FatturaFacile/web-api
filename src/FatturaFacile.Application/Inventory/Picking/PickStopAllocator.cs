// <copyright file="PickStopAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Takes the stock of a pick request: each request takes its quants in the picking strategy order (FEFO, FIFO or LIFO) and holds them.
/// What the warehouse cannot cover is returned as a shortage, not invented as a stop.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="quants">The stock quants.</param>
/// <param name="planner">The allocation planner.</param>
public sealed class PickStopAllocator(IRepository<StockItem> items, IRepository<StockQuant> quants, StockAllocationPlanner planner)
{
    /// <summary>
    /// Takes the stock of the requests.
    /// </summary>
    /// <param name="warehouse">The warehouse to pick from.</param>
    /// <param name="requests">The requests: item, quantity and the lot to restrict to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stops, and the JSON-ready shortages.</returns>
    public Task<PickAllocation> AllocateAsync(Warehouse warehouse, IReadOnlyList<(Guid StockItemId, decimal Quantity, Guid? LotId)> requests, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(requests);
        return AllocateCoreAsync(warehouse, requests, cancellationToken);
    }

    private async Task<PickAllocation> AllocateCoreAsync(Warehouse warehouse, IReadOnlyList<(Guid StockItemId, decimal Quantity, Guid? LotId)> requests, CancellationToken cancellationToken)
    {
        var stops = new List<PickStop>();
        var shortages = new List<Dictionary<string, string>>();
        var taken = new Dictionary<Guid, decimal>();
        foreach (var (itemId, quantity, lotId) in requests)
        {
            var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
            var requested = InventoryMath.Quantity(quantity);
            var remaining = requested;
            foreach (var available in await planner.AvailabilityAsync(item, warehouse, cancellationToken).ConfigureAwait(false))
            {
                if (remaining <= 0m)
                {
                    break;
                }

                if (lotId is not null && available.LotId != lotId)
                {
                    continue;
                }

                var free = decimal.Parse(available.QuantityAvailable, CultureInfo.InvariantCulture) - taken.GetValueOrDefault(available.QuantId);
                var share = Math.Min(free, remaining);
                if (share <= 0m)
                {
                    continue;
                }

                var quant = await quants.GetByIdAsync(available.QuantId, cancellationToken).ConfigureAwait(false)
                    ?? throw EntityNotFoundException.For(nameof(StockQuant), available.QuantId);
                quant.SetReserved(InventoryMath.Quantity(quant.QuantityReserved + share));
                quants.Update(quant);
                taken[available.QuantId] = taken.GetValueOrDefault(available.QuantId) + share;
                stops.Add(new PickStop(itemId, available.WarehouseBinId, available.LotId, share));
                remaining -= share;
            }

            if (remaining > 0m)
            {
                shortages.Add(new Dictionary<string, string>(StringComparer.Ordinal)
                {
                    ["stock_item_id"] = itemId.ToString(),
                    ["requested"] = requested.ToString("0.0000", CultureInfo.InvariantCulture),
                    ["short"] = remaining.ToString("0.0000", CultureInfo.InvariantCulture),
                });
            }
        }

        return new PickAllocation(stops, shortages);
    }
}
