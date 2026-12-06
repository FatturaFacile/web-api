// <copyright file="ReceivableItemListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The columns of the receivable items grid.
/// </summary>
public static class ReceivableItemListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<ReceivableOpenItem> Columns { get; } = new GridColumnMap<ReceivableOpenItem>()
        .Add("id", i => i.Id)
        .Add("customer_id", i => i.CustomerId)
        .Add("invoice_id", i => i.InvoiceId)
        .Add("document_type", i => i.DocumentType)
        .Add("document_number", i => i.DocumentNumber)
        .Add("currency", i => i.Currency)
        .Add("original_amount", i => i.OriginalAmount)
        .Add("open_amount", i => i.OpenAmount)
        .Add("issue_date", i => i.IssueDate)
        .Add("due_date", i => i.DueDate)
        .Add("value_date", i => i.ValueDate)
        .Add("status", i => i.Status)
        .Add("created_at", i => i.CreatedAt);
}
