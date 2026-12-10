// <copyright file="MarginDocumentLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Quoting;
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
/// <param name="cpqQuotes">The interactive quotes of the quoting module.</param>
/// <param name="cpqLines">The lines of the interactive quotes.</param>
public sealed class MarginDocumentLoader(
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<CpqQuote> cpqQuotes,
    IRepository<CpqQuoteLine> cpqLines)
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
            MarginDocumentTypes.CpqQuote => LoadCpqQuoteAsync(documentId, cancellationToken),
            _ => Task.FromResult<MarginDocument?>(null),
        };
    }

    private static MarginDocumentLine ToMarginLine(CpqQuoteLine line) => new(line.ProductId, line.UnitPrice, line.DiscountPercent, line.UnitCost);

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

    private async Task<MarginDocument?> LoadCpqQuoteAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await cpqQuotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (quote is null)
        {
            return null;
        }

        var lines = await cpqLines.ListAsync(l => l.QuoteId == id, cancellationToken).ConfigureAwait(false);
        var priced = lines.Where(l => CpqLineTypes.IsPriced(l.LineType)).OrderBy(l => l.SortOrder).ToList();
        return new MarginDocument(quote.Id, PriceListId: null, [.. priced.Select(ToMarginLine)]);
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
