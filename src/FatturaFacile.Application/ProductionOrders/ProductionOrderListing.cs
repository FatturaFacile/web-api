// <copyright file="ProductionOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The grid columns of production orders.</summary>
public static class ProductionOrderListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ManufacturingProductionOrder> Columns { get; } = new GridColumnMap<ManufacturingProductionOrder>()
        .Add("id", x => x.Id)
        .Add("order_number", x => x.OrderNumber)
        .Add("mfg_item_id", x => x.ItemId)
        .Add("status", x => x.Status)
        .Add("target_quantity", x => x.TargetQuantity)
        .Add("completed_quantity", x => x.CompletedQuantity)
        .Add("planned_start_date", x => x.PlannedStartDate)
        .Add("planned_end_date", x => x.PlannedEndDate)
        .Add("created_at", x => x.CreatedAt);
}
