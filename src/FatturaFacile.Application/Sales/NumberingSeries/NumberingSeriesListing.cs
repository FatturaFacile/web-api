// <copyright file="NumberingSeriesListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Listing rules of the numbering series: the grid columns.
/// </summary>
public static class NumberingSeriesListing
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<DocumentSequence> Columns { get; } = new GridColumnMap<DocumentSequence>()
        .Add("id", s => s.Id)
        .Add("document_type", s => s.DocumentType)
        .Add("fiscal_year", s => s.FiscalYear)
        .Add("prefix", s => s.Prefix)
        .Add("padding", s => s.Padding)
        .Add("last_number", s => s.LastNumber)
        .Add("updated_at", s => s.UpdatedAt);
}
