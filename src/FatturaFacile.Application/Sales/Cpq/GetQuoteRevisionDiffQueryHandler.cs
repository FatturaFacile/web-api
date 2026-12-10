// <copyright file="GetQuoteRevisionDiffQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="GetQuoteRevisionDiffQuery"/>: cost and margin deltas are hidden from the roles that do not see costs.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The quote lines.</param>
/// <param name="visibility">The cost visibility rule.</param>
public sealed class GetQuoteRevisionDiffQueryHandler(IRepository<Quote> quotes, QuoteLineStore lines, QuoteCostVisibility visibility)
    : IRequestHandler<GetQuoteRevisionDiffQuery, QuoteDiffDto>
{
    /// <inheritdoc />
    public Task<QuoteDiffDto> Handle(GetQuoteRevisionDiffQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteDiffDto> HandleCoreAsync(GetQuoteRevisionDiffQuery query, CancellationToken cancellationToken)
    {
        var from = await quotes.GetByIdAsync(query.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), query.QuoteId);
        var to = await quotes.GetByIdAsync(query.OtherId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), query.OtherId);
        var showCost = await visibility.CanViewCostAsync(cancellationToken).ConfigureAwait(false);
        var fromItems = await lines.ListAsync(from.Id, cancellationToken).ConfigureAwait(false);
        var toItems = await lines.ListAsync(to.Id, cancellationToken).ConfigureAwait(false);
        return QuoteRevisionDiffer.Compare(from, fromItems, to, toItems, showCost);
    }
}
