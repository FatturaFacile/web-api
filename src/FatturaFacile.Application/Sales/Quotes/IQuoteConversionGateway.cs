// <copyright file="IQuoteConversionGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Creates the downstream document of an accepted, convertible quote: a sales order, a delivery note or an invoice. The
/// slices that own those documents provide the implementation; the quote slice only checks that the quote may be
/// converted (status and validity) and hands it over. An implementation ends the quote accepted (see
/// <see cref="Quote.MarkConvertedToOrder(Guid)"/>) and records the link to the order.
/// </summary>
public interface IQuoteConversionGateway
{
    /// <summary>
    /// Converts the quote into a sales order, confirmed behind the credit check of the company.
    /// </summary>
    /// <param name="quote">The tracked quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created order.</returns>
    public Task<QuoteConversionOutcome> ConvertToOrderAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken);

    /// <summary>
    /// Ships the quote straight away: creates and issues a delivery note with every line of the quote.
    /// </summary>
    /// <param name="quote">The tracked quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="transport">The validated transport data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created delivery note.</returns>
    public Task<QuoteConversionOutcome> CreateDeliveryNoteAsync(Quote quote, IReadOnlyList<QuoteItem> items, QuoteDeliveryNoteRequest transport, CancellationToken cancellationToken);

    /// <summary>
    /// Invoices the quote directly.
    /// </summary>
    /// <param name="quote">The tracked quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created invoice.</returns>
    public Task<QuoteConversionOutcome> CreateInvoiceAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken);
}
