// <copyright file="GetPortalQuoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="GetPortalQuoteQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="quoteItems">The quote line repository.</param>
public sealed class GetPortalQuoteQueryHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems)
    : IRequestHandler<GetPortalQuoteQuery, PortalQuoteDto>
{
    /// <inheritdoc/>
    public Task<PortalQuoteDto> Handle(GetPortalQuoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalQuoteDto> HandleCoreAsync(GetPortalQuoteQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(request.QuoteId, cancellationToken).ConfigureAwait(false);
        return quote is null || quote.ContactId != session.ContactId || string.Equals(quote.Status, QuoteStatus.Draft, StringComparison.Ordinal)
            ? throw PortalErrors.ResourceNotFound("Quote not found.")
            : await PortalQuoteMapper.ToDtoAsync(quote, quoteItems, cancellationToken).ConfigureAwait(false);
    }
}
