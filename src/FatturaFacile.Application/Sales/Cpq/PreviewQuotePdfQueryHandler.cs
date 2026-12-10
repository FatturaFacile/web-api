// <copyright file="PreviewQuotePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="PreviewQuotePdfQuery"/>: the same renderer as the public signature page, without a signature certificate.
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The quote lines.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class PreviewQuotePdfQueryHandler(IRepository<Quote> quotes, QuoteLineStore lines, QuotePdfRenderer renderer)
    : IRequestHandler<PreviewQuotePdfQuery, QuotePdfFile>
{
    /// <inheritdoc />
    public Task<QuotePdfFile> Handle(PreviewQuotePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuotePdfFile> HandleCoreAsync(PreviewQuotePdfQuery query, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(query.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), query.QuoteId);
        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        return await renderer.RenderAsync(quote, items, query.Locale!, query.ShowTechnicalDetails, signature: null, cancellationToken).ConfigureAwait(false);
    }
}
