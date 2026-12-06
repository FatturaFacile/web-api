// <copyright file="PurchaseReturnListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// The grid columns of the purchase returns list (filter, sort and column values).
/// </summary>
public static class PurchaseReturnListing
{
    /// <summary>
    /// Gets the columns of the list.
    /// </summary>
    public static GridColumnMap<PurchaseReturn> Columns { get; } = new GridColumnMap<PurchaseReturn>()
        .Add("id", r => r.Id)
        .Add("return_number", r => r.ReturnNumber)
        .Add("purchase_order_id", r => r.PurchaseOrderId)
        .Add("supplier_id", r => r.SupplierId)
        .Add("return_date", r => r.ReturnDate)
        .Add("status", r => r.Status)
        .Add("total_amount", r => (double)r.TotalAmount)
        .Add("reason", r => r.Reason)
        .Add("created_at", r => r.CreatedAt);
}
