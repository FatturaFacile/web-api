// <copyright file="GetPublicQuoteSignaturePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="GetPublicQuoteSignaturePdfQuery"/>.
/// </summary>
/// <param name="links">The signature link rules.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The lines of the quotes.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class GetPublicQuoteSignaturePdfQueryHandler(QuoteSignatureLinks links, IRepository<Quote> quotes, QuoteLineStore lines, QuotePdfRenderer renderer)
    : IRequestHandler<GetPublicQuoteSignaturePdfQuery, QuotePdfFile>
{
    /// <inheritdoc />
    public Task<QuotePdfFile> Handle(GetPublicQuoteSignaturePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuotePdfFile> HandleCoreAsync(GetPublicQuoteSignaturePdfQuery query, CancellationToken cancellationToken)
    {
        var link = await links.ResolveAsync(query.Token, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(link.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), link.QuoteId);
        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        var locale = CpqLocales.IsSupported(query.Locale) ? query.Locale! : link.Locale;
        return await renderer.RenderAsync(quote, items, locale, showTechnicalDetails: true, signature: null, cancellationToken).ConfigureAwait(false);
    }
}
