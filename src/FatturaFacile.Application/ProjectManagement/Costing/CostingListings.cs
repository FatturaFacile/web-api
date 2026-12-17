// <copyright file="CostingListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The grid columns of costs and change orders.</summary>
public static class CostingListings
{
    /// <summary>Gets the columns of the costs.</summary>
    public static GridColumnMap<PrjCostEntry> Costs { get; } = new GridColumnMap<PrjCostEntry>()
        .Add("id", x => x.Id)
        .Add("incurred_date", x => x.IncurredDate)
        .Add("total_cost", x => x.TotalCost)
        .Add("cost_category", x => x.CostCategory)
        .Add("approval_status", x => x.ApprovalStatus);

    /// <summary>Gets the columns of the change orders.</summary>
    public static GridColumnMap<PrjChangeOrder> ChangeOrders { get; } = new GridColumnMap<PrjChangeOrder>()
        .Add("id", x => x.Id)
        .Add("order_number", x => x.OrderNumber)
        .Add("title", x => x.Title)
        .Add("status", x => x.Status)
        .Add("cost_impact_amount", x => x.CostImpactAmount);
}
