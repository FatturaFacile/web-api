// <copyright file="PaymentImportListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Listing rules of the bank statement imports: the grid columns.
/// </summary>
public static class PaymentImportListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<PaymentImport> Columns { get; } = new GridColumnMap<PaymentImport>()
        .Add("id", i => i.Id)
        .Add("file_name", i => i.FileName)
        .Add("format", i => i.Format)
        .Add("total_entries", i => i.TotalEntries)
        .Add("matched_entries", i => i.MatchedEntries)
        .Add("duplicate_entries", i => i.DuplicateEntries)
        .Add("created_at", i => i.CreatedAt);
}
