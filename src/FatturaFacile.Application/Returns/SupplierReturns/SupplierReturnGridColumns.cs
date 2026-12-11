// <copyright file="SupplierReturnGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// The columns of the supplier return list a grid request can sort and filter by.
/// </summary>
public static class SupplierReturnGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<SupplierReturn> Map { get; } = new GridColumnMap<SupplierReturn>()
        .Add("id", r => r.Id)
        .Add("return_number", r => r.ReturnNumber)
        .Add("status", r => r.Status)
        .Add("supplier_id", r => r.SupplierId)
        .Add("warehouse_id", r => r.WarehouseId)
        .Add("rma_id", r => r.RmaId)
        .Add("reason_code", r => r.ReasonCode)
        .Add("tracking_number", r => r.TrackingNumber)
        .Add("created_at", r => r.CreatedAt);
}
