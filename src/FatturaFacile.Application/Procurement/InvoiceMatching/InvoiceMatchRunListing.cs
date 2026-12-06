// <copyright file="InvoiceMatchRunListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The columns of the matching run list that can be sorted and filtered.
/// </summary>
public static class InvoiceMatchRunListing
{
    /// <summary>
    /// Gets the columns.
    /// </summary>
    public static GridColumnMap<InvoiceMatchingRun> Columns { get; } = new GridColumnMap<InvoiceMatchingRun>()
        .Add("id", r => r.Id)
        .Add("passive_invoice_id", r => r.PassiveInvoiceId)
        .Add("purchase_order_id", r => r.PurchaseOrderId)
        .Add("supplier_id", r => r.SupplierId)
        .Add("match_type", r => r.MatchType)
        .Add("status", r => r.Status)
        .Add("trigger", r => r.Trigger)
        .Add("reference_source", r => r.ReferenceSource)
        .Add("currency", r => r.Currency)
        .Add("line_count", r => r.LineCount)
        .Add("discrepancy_count", r => r.DiscrepancyCount)
        .Add("evaluated_at", r => r.EvaluatedAt)
        .Add("blocked_at", r => r.BlockedAt)
        .Add("released_at", r => r.ReleasedAt);
}
