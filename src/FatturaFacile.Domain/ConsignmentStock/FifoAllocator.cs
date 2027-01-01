// <copyright file="FifoAllocator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ConsignmentStock;

/// <summary>
/// Allocates a quantity to the oldest delivery notes first.
/// </summary>
public static class FifoAllocator
{
    /// <summary>Allocates.</summary>
    /// <param name="lots">The open lots, in the order that breaks the ties of the delivery date.</param>
    /// <param name="quantity">The quantity.</param>
    /// <returns>The allocations.</returns>
    /// <exception cref="Exceptions.BusinessRuleViolationException">The quantity is not positive or more than what is open.</exception>
    public static IReadOnlyList<LotAllocation> Allocate(IReadOnlyList<LotBalance> lots, decimal quantity)
    {
        ArgumentNullException.ThrowIfNull(lots);
        if (quantity <= 0m)
        {
            throw ConsignmentViolations.Rule("QUANTITY_POSITIVE");
        }

        var available = lots.Sum(l => l.RemainingQuantity);
        if (quantity > available)
        {
            throw ConsignmentViolations.Rule("INSUFFICIENT_OPEN_QUANTITY", ("requested", quantity), ("available", available));
        }

        var left = quantity;
        var allocations = new List<LotAllocation>();
        foreach (var lot in lots.OrderBy(l => l.DeliveryDate))
        {
            var take = Math.Min(left, lot.RemainingQuantity);
            if (take <= 0m)
            {
                continue;
            }

            allocations.Add(new LotAllocation(lot.LotId, lot.ProductId, take, lot.UnitPrice, lot.TaxRate, lot.DdtNumber, lot.DdtDate, lot.BatchOrSerialNumber));
            left -= take;
        }

        return allocations;
    }
}
