// <copyright file="CpqQuoteListFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Quoting;

/// <summary>
/// The query string of the quote list.
/// </summary>
public sealed class CpqQuoteListFilter
{
    /// <summary>Gets or sets the status to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the customer record to keep.</summary>
    [FromQuery(Name = "contact_id")]
    public string? ContactId { get; set; }

    /// <summary>Gets or sets the sales representative to keep.</summary>
    [FromQuery(Name = "sales_rep_id")]
    public string? SalesRepId { get; set; }

    /// <summary>Gets or sets the day the validity must not exceed.</summary>
    [FromQuery(Name = "expiring_before")]
    public string? ExpiringBefore { get; set; }

    /// <summary>Gets or sets the page size, from 1 to 100; absent for the default.</summary>
    [FromQuery(Name = "per_page")]
    public string? PerPage { get; set; }

    /// <summary>Gets or sets the quote whose revisions to keep.</summary>
    [FromQuery(Name = "root_quote_id")]
    public string? RootQuoteId { get; set; }

    /// <summary>Gets or sets the page number.</summary>
    [FromQuery(Name = "page")]
    public int? Page { get; set; }
}
