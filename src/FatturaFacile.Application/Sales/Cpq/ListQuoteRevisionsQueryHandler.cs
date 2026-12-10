// <copyright file="ListQuoteRevisionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="ListQuoteRevisionsQuery"/>: the revisions share the group of the first quote.
/// </summary>
/// <param name="quotes">The quotes.</param>
public sealed class ListQuoteRevisionsQueryHandler(IRepository<Quote> quotes)
    : IRequestHandler<ListQuoteRevisionsQuery, IReadOnlyList<QuoteRevisionDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<QuoteRevisionDto>> Handle(ListQuoteRevisionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.QuoteId, cancellationToken);
    }

    private async Task<IReadOnlyList<QuoteRevisionDto>> HandleCoreAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), quoteId);
        var group = quote.QuoteGroupUuid ?? quote.Id;
        var revisions = await quotes.ListAsync(q => q.Id == group || q.QuoteGroupUuid == group, cancellationToken).ConfigureAwait(false);
        return [.. revisions.OrderBy(q => q.RevisionNumber).ThenBy(q => q.CreatedAt).Select(QuoteRevisionDto.From)];
    }
}
