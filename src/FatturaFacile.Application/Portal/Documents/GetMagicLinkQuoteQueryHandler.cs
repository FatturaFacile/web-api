// <copyright file="GetMagicLinkQuoteQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="GetMagicLinkQuoteQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="quoteItems">The quote item repository.</param>
public sealed class GetMagicLinkQuoteQueryHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    IRepository<QuoteItem> quoteItems)
    : IRequestHandler<GetMagicLinkQuoteQuery, PortalQuoteDto>
{
    /// <inheritdoc/>
    public Task<PortalQuoteDto> Handle(GetMagicLinkQuoteQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalQuoteDto> HandleCoreAsync(GetMagicLinkQuoteQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var quote = await PortalQuoteWorkflow.ResolveMagicLinkQuoteAsync(accessToken, quotes, cancellationToken).ConfigureAwait(false);

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "quote_viewed",
            subjectType: "quote",
            subjectId: quote.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await PortalQuoteMapper.ToDtoAsync(quote, quoteItems, cancellationToken).ConfigureAwait(false);
    }
}
