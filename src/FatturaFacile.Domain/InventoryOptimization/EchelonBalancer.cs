// <copyright file="EchelonBalancer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The echelon balancer.</summary>
public static class EchelonBalancer
{
    /// <summary>The transfer fixed cost ratio.</summary>
    public const double TransferFixedCostRatio = 0.25;

    /// <summary>The transfer handling rate pct.</summary>
    public const double TransferHandlingRatePct = 1.0;

    /// <summary>Runs the balance operation.</summary>
    /// <param name="positions">The positions.</param>
    /// <param name="excessDays">The excess days.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyDictionary<(Guid Item, Guid Warehouse), EchelonNeed> Balance(IReadOnlyList<EchelonPosition> positions, int excessDays)
    {
        ArgumentNullException.ThrowIfNull(positions);
        var excess = positions.ToDictionary(p => (p.StockItemId, p.WarehouseId), Excess);
        var remaining = new Dictionary<(Guid, Guid), double>(excess);
        var donors = positions.Where(p => p.Available > 0).ToLookup(p => p.StockItemId);
        var result = new Dictionary<(Guid, Guid), EchelonNeed>();
        var inNeed = positions.Where(p => p.ReorderPoint > 0 && p.Available <= p.ReorderPoint)
            .OrderByDescending(p => p.ReorderPoint - p.Available).ThenBy(p => p.StockItemId).ThenBy(p => p.WarehouseId);
        foreach (var need in inNeed)
        {
            var needed = Math.Max(need.EconomicOrderQuantity, need.ReorderPoint + need.SafetyStock - need.Available);
            var left = needed;
            var transfers = new List<EchelonTransfer>();
            var candidates = donors[need.StockItemId]
                .Where(d => d.WarehouseId != need.WarehouseId && Math.Floor(remaining[(d.StockItemId, d.WarehouseId)]) >= 1)
                .OrderByDescending(d => d.IsHub).ThenByDescending(d => remaining[(d.StockItemId, d.WarehouseId)]).ThenBy(d => d.WarehouseId)
                .ToList();
            foreach (var donor in candidates)
            {
                var slot = (donor.StockItemId, donor.WarehouseId);
                var quantity = Math.Min(Math.Ceiling(left), Math.Floor(remaining[slot]));
                if (left <= 0 || quantity < 1)
                {
                    break;
                }

                var cost = Math.Round((TransferFixedCostRatio * need.OrderingCost) + (TransferHandlingRatePct / 100 * quantity * need.UnitCost), 2, MidpointRounding.AwayFromZero);
                var covered = needed > 0 ? Math.Min(1, quantity / needed) : 0;
                var savings = Math.Round((need.OrderingCost * covered) + (quantity * need.UnitHoldingCost * excessDays / 365), 2, MidpointRounding.AwayFromZero);
                if (savings < cost)
                {
                    continue;
                }

                transfers.Add(new EchelonTransfer(donor.WarehouseId, quantity, donor.Available, excess[slot], cost, savings));
                remaining[slot] -= quantity;
                left -= quantity;
            }

            var moved = transfers.Sum(t => t.Quantity);
            result[(need.StockItemId, need.WarehouseId)] = new EchelonNeed(needed, moved, Math.Max(0, needed - moved), transfers);
        }

        return result;
    }

    /// <summary>Runs the excess operation.</summary>
    /// <param name="position">The position.</param>
    /// <returns>The result.</returns>
    public static double Excess(EchelonPosition position)
    {
        ArgumentNullException.ThrowIfNull(position);
        return Math.Max(0, position.Available - Math.Max(position.ReorderPoint, position.SeasonalDailyDemand * position.ExcessDays));
    }
}
