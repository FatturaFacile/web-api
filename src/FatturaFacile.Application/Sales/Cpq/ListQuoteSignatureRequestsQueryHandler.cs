// <copyright file="ListQuoteSignatureRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="ListQuoteSignatureRequestsQuery"/>.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="requests">The signature links.</param>
public sealed class ListQuoteSignatureRequestsQueryHandler(IRepository<Quote> quotes, IRepository<QuoteSignatureRequest> requests)
    : IRequestHandler<ListQuoteSignatureRequestsQuery, IReadOnlyList<QuoteSignatureRequestDto>>
{
    /// <inheritdoc />
    public Task<IReadOnlyList<QuoteSignatureRequestDto>> Handle(ListQuoteSignatureRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.QuoteId, cancellationToken);
    }

    private async Task<IReadOnlyList<QuoteSignatureRequestDto>> HandleCoreAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        _ = await quotes.GetByIdAsync(quoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), quoteId);
        var rows = await requests.ListAsync(r => r.QuoteId == quoteId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Select(QuoteSignatureRequestDto.From)];
    }
}
