// <copyright file="GetQuoteMarginQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="GetQuoteMarginQuery"/>: the lines the customer pays for, optional lines included only when selected.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The quote lines.</param>
/// <param name="visibility">The cost visibility rule.</param>
public sealed class GetQuoteMarginQueryHandler(IRepository<Quote> quotes, QuoteLineStore lines, QuoteCostVisibility visibility)
    : IRequestHandler<GetQuoteMarginQuery, MarginResult>
{
    /// <inheritdoc />
    public Task<MarginResult> Handle(GetQuoteMarginQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.QuoteId, cancellationToken);
    }

    private async Task<MarginResult> HandleCoreAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), quoteId);
        await visibility.EnsureCanViewCostAsync(cancellationToken).ConfigureAwait(false);
        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        return MarginCalculator.Calculate(QuoteMarginLines.From(items));
    }
}
