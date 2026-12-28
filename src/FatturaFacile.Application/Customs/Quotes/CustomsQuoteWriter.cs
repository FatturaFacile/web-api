// <copyright file="CustomsQuoteWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.Quotes;

/// <summary>Numbers and stores a new quote with its lines; call it inside a transaction.</summary>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The lines.</param>
/// <param name="sequence">The document series.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="store">The presentation of a quote.</param>
public sealed class CustomsQuoteWriter(
    IRepository<CustomsQuote> quotes,
    IRepository<CustomsQuoteLine> lines,
    IDocumentSequence sequence,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    CustomsQuoteStore store)
{
    /// <summary>Stores the quote as a draft, with the total of its lines.</summary>
    /// <param name="quote">The header.</param>
    /// <param name="drafts">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    public Task<CustomsQuoteDto> WriteAsync(CustomsQuote quote, IReadOnlyList<CustomsQuoteLine> drafts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(drafts);
        return WriteCoreAsync(quote, drafts, cancellationToken);
    }

    private async Task<CustomsQuoteDto> WriteCoreAsync(CustomsQuote quote, IReadOnlyList<CustomsQuoteLine> drafts, CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.FreightQuote, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
        quote.QuoteNumber = number.Number;
        quote.Status = CustomsQuoteStatuses.Draft;
        var position = 0;
        foreach (var line in drafts)
        {
            line.QuoteId = quote.Id;
            line.LineNumber = ++position;
            line.LineTotal = CustomsFreightPricing.Round(line.Quantity * line.UnitPrice);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
        }

        quote.TotalAmount = drafts.Sum(l => l.LineTotal);
        await quotes.AddAsync(quote, cancellationToken).ConfigureAwait(false);

        // Saved before presenting, so that the answer carries the creation time.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return store.Present(quote, drafts);
    }
}
