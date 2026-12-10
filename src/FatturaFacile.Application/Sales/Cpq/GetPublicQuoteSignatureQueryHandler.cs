// <copyright file="GetPublicQuoteSignatureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Handles <see cref="GetPublicQuoteSignatureQuery"/>.
/// </summary>
/// <param name="links">The signature link rules.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="lines">The lines of the quotes.</param>
public sealed class GetPublicQuoteSignatureQueryHandler(QuoteSignatureLinks links, IRepository<Quote> quotes, QuoteLineStore lines)
    : IRequestHandler<GetPublicQuoteSignatureQuery, PublicQuoteSignaturePageDto>
{
    /// <inheritdoc />
    public Task<PublicQuoteSignaturePageDto> Handle(GetPublicQuoteSignatureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Token, cancellationToken);
    }

    private async Task<PublicQuoteSignaturePageDto> HandleCoreAsync(string? token, CancellationToken cancellationToken)
    {
        var link = await links.ResolveAsync(token, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(link.QuoteId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Quote), link.QuoteId);
        var items = await lines.ListAsync(quote.Id, cancellationToken).ConfigureAwait(false);
        return new PublicQuoteSignaturePageDto(link.Locale, link.ExpiresAt, PublicQuoteDto.From(quote, items));
    }
}
