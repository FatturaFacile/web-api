// <copyright file="RfqLegacyQuoteLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// One line of a quote the buyer records for a supplier (the legacy flow).
/// </summary>
public sealed record RfqLegacyQuoteLineInput
{
    /// <summary>
    /// Gets the RFQ line the quote answers.
    /// </summary>
    public Guid RfqLineId { get; init; }

    /// <summary>
    /// Gets the unit price.
    /// </summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>
    /// Gets the quoted quantity (the RFQ quantity when omitted).
    /// </summary>
    public decimal? Quantity { get; init; }

    /// <summary>
    /// Gets the tax rate in percent (22 when omitted).
    /// </summary>
    public decimal? TaxRate { get; init; }

    /// <summary>
    /// Gets the lead time of the line in days.
    /// </summary>
    public int? LeadTimeDays { get; init; }
}
