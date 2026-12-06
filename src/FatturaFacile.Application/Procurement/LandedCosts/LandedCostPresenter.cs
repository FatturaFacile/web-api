// <copyright file="LandedCostPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Builds the landed cost resource.
/// </summary>
public static class LandedCostPresenter
{
    /// <summary>
    /// Maps a landed cost.
    /// </summary>
    /// <param name="cost">The landed cost.</param>
    /// <param name="allocations">The allocations, or <see langword="null"/> to leave them out of the resource.</param>
    /// <returns>The resource.</returns>
    public static LandedCostDto Map(LandedCost cost, IEnumerable<LandedCostAllocation>? allocations)
    {
        ArgumentNullException.ThrowIfNull(cost);
        return new LandedCostDto(
            cost.Id,
            cost.LandedCostNumber,
            cost.CostType,
            cost.AllocationMethod,
            cost.Status,
            ProcurementDecimal.Text(cost.Amount),
            cost.Currency,
            cost.CostDate,
            cost.Description,
            cost.PassiveInvoiceId,
            cost.SupplierId,
            cost.PostedAt,
            cost.JournalEntryId,
            allocations?.Select(Map).ToList());
    }

    private static LandedCostAllocationDto Map(LandedCostAllocation allocation) => new(
        allocation.PurchaseReceiptId,
        allocation.PurchaseReceiptLineId,
        allocation.StockItemId,
        ProcurementDecimal.Text(allocation.BasisValue, 4),
        ProcurementDecimal.Text(allocation.AllocatedAmount));
}
