// <copyright file="OpenItemListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The columns of the supplier ledger grid, in the names of the "accounts-payable" API.
/// </summary>
public static class OpenItemListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<PayableOpenItem> Columns { get; } = new GridColumnMap<PayableOpenItem>()
        .Add("id", i => i.Id)
        .Add("supplier_id", i => i.SupplierId)
        .Add("kind", i => i.Kind)
        .Add("status", i => i.Status)
        .Add("document_number", i => i.DocumentNumber)
        .Add("document_date", i => i.DocumentDate)
        .Add("due_date", i => i.DueDate)
        .Add("currency", i => i.Currency)
        .Add("original_amount", i => i.OriginalAmount)
        .Add("open_amount", i => i.OpenAmount)
        .Add("created_at", i => i.CreatedAt);
}
