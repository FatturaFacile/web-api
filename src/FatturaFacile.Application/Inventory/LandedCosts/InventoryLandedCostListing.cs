// <copyright file="InventoryLandedCostListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// The columns of the landed cost grid.
/// </summary>
public static class InventoryLandedCostListing
{
    /// <summary>
    /// Gets the columns a client can sort and filter on.
    /// </summary>
    public static GridColumnMap<InventoryLandedCostDocument> Columns { get; } = new GridColumnMap<InventoryLandedCostDocument>()
        .Add("id", d => d.Id)
        .Add("number", d => d.Number)
        .Add("status", d => d.Status)
        .Add("cost_type", d => d.CostType)
        .Add("allocation_key", d => d.AllocationKey)
        .Add("currency", d => d.Currency)
        .Add("total_amount", d => d.TotalAmount)
        .Add("document_date", d => d.DocumentDate)
        .Add("created_at", d => d.CreatedAt);
}
