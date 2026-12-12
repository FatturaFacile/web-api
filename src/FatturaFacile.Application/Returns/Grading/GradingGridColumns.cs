// <copyright file="GradingGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// The columns of the grading inspection and refurbished item lists a grid request can sort and filter by.
/// </summary>
public static class GradingGridColumns
{
    /// <summary>Gets the column map of the inspections.</summary>
    public static GridColumnMap<ReturnGradingInspection> Inspections { get; } = new GridColumnMap<ReturnGradingInspection>()
        .Add("id", i => i.Id)
        .Add("inspection_number", i => i.InspectionNumber)
        .Add("grade", i => i.Grade)
        .Add("disposition", i => i.Disposition)
        .Add("product_id", i => i.ProductId)
        .Add("customer_return_id", i => i.CustomerReturnId)
        .Add("rma_id", i => i.RmaId)
        .Add("inspected_at", i => i.InspectedAt)
        .Add("created_at", i => i.CreatedAt);

    /// <summary>Gets the column map of the refurbished items.</summary>
    public static GridColumnMap<RefurbishedItem> Items { get; } = new GridColumnMap<RefurbishedItem>()
        .Add("id", i => i.Id)
        .Add("refurbished_sku", i => i.RefurbishedSku)
        .Add("grade", i => i.Grade)
        .Add("original_product_id", i => i.OriginalProductId)
        .Add("work_order_status", i => i.WorkOrderStatus)
        .Add("is_available", i => i.IsAvailable)
        .Add("created_at", i => i.CreatedAt);
}
