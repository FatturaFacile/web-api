// <copyright file="LandedCostListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// The columns of the landed cost grid.
/// </summary>
public static class LandedCostListing
{
    /// <summary>
    /// Gets the columns the grid can sort and filter on.
    /// </summary>
    public static GridColumnMap<LandedCost> Columns { get; } = new GridColumnMap<LandedCost>()
        .Add("id", c => c.Id)
        .Add("landed_cost_number", c => c.LandedCostNumber)
        .Add("cost_type", c => c.CostType)
        .Add("allocation_method", c => c.AllocationMethod)
        .Add("status", c => c.Status)
        .Add("amount", c => (double)c.Amount)
        .Add("currency", c => c.Currency)
        .Add("cost_date", c => c.CostDate)
        .Add("supplier_id", c => c.SupplierId)
        .Add("passive_invoice_id", c => c.PassiveInvoiceId)
        .Add("created_at", c => c.CreatedAt);
}
