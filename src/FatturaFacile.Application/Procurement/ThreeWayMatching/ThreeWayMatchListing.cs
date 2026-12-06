// <copyright file="ThreeWayMatchListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// The columns of the three-way match list that can be sorted and filtered.
/// </summary>
public static class ThreeWayMatchListing
{
    /// <summary>
    /// Gets the columns.
    /// </summary>
    public static GridColumnMap<ThreeWayMatchLog> Columns { get; } = new GridColumnMap<ThreeWayMatchLog>()
        .Add("id", l => l.Id)
        .Add("purchase_order_id", l => l.PurchaseOrderId)
        .Add("purchase_receipt_id", l => l.PurchaseReceiptId)
        .Add("passive_invoice_id", l => l.PassiveInvoiceId)
        .Add("match_status", l => l.MatchStatus)
        .Add("evaluated_at", l => l.EvaluatedAt)
        .Add("approved_by", l => l.ApprovedBy);
}
