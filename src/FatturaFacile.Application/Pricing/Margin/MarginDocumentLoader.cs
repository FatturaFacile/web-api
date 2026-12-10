// <copyright file="MarginDocumentLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// Loads the sales quotes and orders the margin guardrail judges.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="quoteItems">The quote lines.</param>
/// <param name="orders">The orders.</param>
/// <param name="orderItems">The order lines.</param>
public sealed class MarginDocumentLoader(
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems)
{
    /// <summary>
    /// Loads a document of the active company.
    /// </summary>
    /// <param name="documentType">The document type (see <see cref="MarginDocumentTypes"/>).</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, or <see langword="null"/> when the type is unknown or the document does not exist.</returns>
    public Task<MarginDocument?> LoadAsync(string documentType, Guid documentId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documentType);
        return documentType switch
        {
            MarginDocumentTypes.SalesQuote => LoadQuoteAsync(documentId, cancellationToken),
            MarginDocumentTypes.SalesOrder => LoadOrderAsync(documentId, cancellationToken),
            _ => Task.FromResult<MarginDocument?>(null),
        };
    }

    private async Task<MarginDocument?> LoadQuoteAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (quote is null)
        {
            return null;
        }

        var items = await quoteItems.ListAsync(i => i.QuoteId == id, cancellationToken).ConfigureAwait(false);
        return new MarginDocument(
            quote.Id,
            quote.PriceListId,
            [.. items.OrderBy(i => i.Position).Select(i => new MarginDocumentLine(i.ProductId, i.UnitPrice, i.DiscountPercentage, i.CostPrice))]);
    }

    private async Task<MarginDocument?> LoadOrderAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (order is null)
        {
            return null;
        }

        var items = await orderItems.ListAsync(i => i.SalesOrderId == id, cancellationToken).ConfigureAwait(false);
        return new MarginDocument(
            order.Id,
            order.PriceListId,
            [.. items.OrderBy(i => i.Position).Select(i => new MarginDocumentLine(i.ProductId, i.UnitPrice, i.DiscountPercentage, i.CostPrice))]);
    }
}
