// <copyright file="PublicQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A quote as the customer sees it on the signature page (Laravel "PublicQuoteResource").
/// </summary>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Date">The date of the quote.</param>
/// <param name="ValidUntil">The date until which the quote is valid.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
/// <param name="AllowOptionalSelection">Whether the customer chooses the optional lines.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The tax total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="Items">The lines.</param>
public sealed record PublicQuoteDto(
    string QuoteNumber,
    DateOnly Date,
    DateOnly? ValidUntil,
    string Currency,
    string Status,
    bool AllowOptionalSelection,
    [property: FixedScaleDecimal(2)] decimal TotalNet,
    [property: FixedScaleDecimal(2)] decimal TotalTax,
    [property: FixedScaleDecimal(2)] decimal TotalGross,
    IReadOnlyList<PublicQuoteItemDto> Items)
{
    /// <summary>
    /// Builds the customer view of a quote.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <returns>The DTO.</returns>
    public static PublicQuoteDto From(Quote quote, IEnumerable<QuoteItem> items)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(items);
        return new PublicQuoteDto(
            quote.QuoteNumber,
            quote.Date,
            quote.ValidUntil,
            quote.Currency,
            quote.Status,
            quote.AllowOptionalSelection,
            quote.TotalNet,
            quote.TotalTax,
            quote.TotalGross,
            [.. items.Select(PublicQuoteItemDto.From)]);
    }
}
