// <copyright file="TransferLineMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Transfers;

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// Spreads the scanned quantities over the lines of a transfer order, refusing wrong items, wrong lots and too many units.
/// </summary>
public static class TransferLineMatcher
{
    /// <summary>Gets what each line still accepts on a leg.</summary>
    /// <param name="lines">The order lines.</param>
    /// <param name="receiving">Whether the leg is the receipt.</param>
    /// <returns>The quantity per line.</returns>
    public static IDictionary<Guid, decimal> Capacity(IReadOnlyList<TransferOrderLineDto> lines, bool receiving)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return lines.ToDictionary(l => l.Id, l => Math.Max(0m, receiving ? Number(l.QuantityInTransit) : Number(l.Quantity) - Number(l.QuantityShipped)));
    }

    /// <summary>Allocates the scanned entries.</summary>
    /// <param name="lines">The order lines.</param>
    /// <param name="scanned">The scanned entries, each with an item.</param>
    /// <param name="receiving">Whether the leg is the receipt.</param>
    /// <returns>The allocations in the order of the lines.</returns>
    /// <exception cref="ScanRefusedException">The scanned lines do not fit the order.</exception>
    public static IReadOnlyList<TransferLineAllocation> Allocate(IReadOnlyList<TransferOrderLineDto> lines, IEnumerable<ScanFlowLine> scanned, bool receiving)
    {
        ArgumentNullException.ThrowIfNull(scanned);
        var remaining = Capacity(lines, receiving);
        var allocations = new Dictionary<Guid, TransferLineAllocation>();
        foreach (var entry in scanned)
        {
            var damaged = receiving ? entry.DamagedQty ?? 0m : 0m;
            var units = (entry.Quantity ?? 0m) + damaged;
            var total = units;
            var sameItem = lines.Where(l => l.StockItemId == entry.StockItemId).ToList();
            if (sameItem.Count == 0)
            {
                throw ScanRefusedException.Because("transfer_wrong_item");
            }

            var candidates = sameItem.Where(l => l.LotId is null || entry.LotId is null || l.LotId == entry.LotId).ToList();
            if (candidates.Count == 0)
            {
                throw ScanRefusedException.Because("wrong_lot", ScanValues.Of(("lot", string.Empty)));
            }

            foreach (var line in candidates)
            {
                var take = Math.Min(units, remaining[line.Id]);
                if (take <= 0m)
                {
                    continue;
                }

                var takeDamaged = Math.Min(damaged, take);
                var current = allocations.GetValueOrDefault(line.Id) ?? new TransferLineAllocation(line.Id, 0m, 0m);
                allocations[line.Id] = current with { Quantity = current.Quantity + take - takeDamaged, DamagedQty = current.DamagedQty + takeDamaged };
                remaining[line.Id] -= take;
                units -= take;
                damaged -= takeDamaged;
            }

            if (units > 0m)
            {
                throw ScanRefusedException.Because(
                    "transfer_over_quantity",
                    ScanValues.Of(("quantity", total), ("remaining", candidates.Sum(l => remaining[l.Id]))));
            }
        }

        return [.. lines.Where(l => allocations.ContainsKey(l.Id)).Select(l => allocations[l.Id])];
    }

    /// <summary>Gets the lines that still have units to scan.</summary>
    /// <param name="lines">The order lines.</param>
    /// <param name="allocations">The allocations so far.</param>
    /// <param name="receiving">Whether the leg is the receipt.</param>
    /// <returns>The line ids.</returns>
    public static IReadOnlyList<Guid> Open(IReadOnlyList<TransferOrderLineDto> lines, IReadOnlyList<TransferLineAllocation> allocations, bool receiving)
    {
        ArgumentNullException.ThrowIfNull(allocations);
        var capacity = Capacity(lines, receiving);
        foreach (var allocation in allocations)
        {
            capacity[allocation.LineId] -= allocation.Quantity + allocation.DamagedQty;
        }

        return [.. capacity.Where(c => c.Value > 0m).Select(c => c.Key)];
    }

    private static decimal Number(string text) => decimal.Parse(text, NumberStyles.Number, CultureInfo.InvariantCulture);
}
