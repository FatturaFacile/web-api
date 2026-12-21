// <copyright file="PortalQuoteListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Grid column mappings for customer portal quotes.
/// </summary>
public static class PortalQuoteListing
{
    /// <summary>Gets the grid columns for portal quotes.</summary>
    public static GridColumnMap<Quote> Columns { get; } = new GridColumnMap<Quote>()
        .Add("id", q => q.Id)
        .Add("quote_number", q => q.QuoteNumber)
        .Add("date", q => q.Date)
        .Add("valid_until", q => q.ValidUntil)
        .Add("currency", q => q.Currency)
        .Add("total_net", q => q.TotalNet)
        .Add("total_tax", q => q.TotalTax)
        .Add("total_gross", q => q.TotalGross)
        .Add("status", q => q.Status);
}
