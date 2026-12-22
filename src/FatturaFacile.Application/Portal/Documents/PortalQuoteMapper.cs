// <copyright file="PortalQuoteMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Shared projection helpers for customer portal quotes.
/// </summary>
internal static class PortalQuoteMapper
{
    /// <summary>Loads line items for a quote and maps it to <see cref="PortalQuoteDto"/>.</summary>
    /// <param name="quote">The quote entity.</param>
    /// <param name="quoteItems">The quote item repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portal quote DTO.</returns>
    public static async Task<PortalQuoteDto> ToDtoAsync(
        Quote quote,
        IRepository<QuoteItem> quoteItems,
        CancellationToken cancellationToken)
    {
        var items = await quoteItems.ListAsync(item => item.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false);
        return ToDto(quote, items);
    }

    /// <summary>Maps a <see cref="Quote"/> and its line items to <see cref="PortalQuoteDto"/>.</summary>
    /// <param name="quote">The quote entity.</param>
    /// <param name="items">The quote line items.</param>
    /// <returns>The portal quote DTO.</returns>
    public static PortalQuoteDto ToDto(Quote quote, IEnumerable<QuoteItem> items) =>
        new(
            quote.Id,
            quote.QuoteNumber,
            quote.Date,
            quote.ValidUntil,
            quote.Currency,
            quote.TotalNet,
            quote.TotalTax,
            quote.TotalGross,
            quote.Status,
            string.Equals(quote.Status, QuoteStatus.Accepted, StringComparison.Ordinal) || quote.SignedAt is not null,
            string.Equals(quote.Status, QuoteStatus.Rejected, StringComparison.Ordinal),
            quote.SignedBy,
            quote.SignedAt,
            quote.Notes,
            quote.CustomText,
            [.. items.OrderBy(x => x.Position).Select(ToItemDto)]);

    /// <summary>Maps a <see cref="QuoteItem"/> to <see cref="PortalQuoteItemDto"/>.</summary>
    /// <param name="item">The quote item.</param>
    /// <returns>The portal quote item DTO.</returns>
    public static PortalQuoteItemDto ToItemDto(QuoteItem item) =>
        new(
            item.Id,
            item.Description,
            item.Quantity,
            item.UnitPrice,
            item.TaxRate,
            item.DiscountPercentage,
            item.LineTotal);
}
