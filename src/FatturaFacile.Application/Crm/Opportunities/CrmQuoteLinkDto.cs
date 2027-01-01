// <copyright file="CrmQuoteLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The quote of a deal.</summary>
public sealed class CrmQuoteLinkDto
{
    /// <summary>Gets or sets the sales quote id.</summary>
    public Guid SalesQuoteId { get; set; }

    /// <summary>Gets or sets the quote number.</summary>
    public string QuoteNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;
}
