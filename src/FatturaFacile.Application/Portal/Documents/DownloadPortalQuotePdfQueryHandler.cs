// <copyright file="DownloadPortalQuotePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="DownloadPortalQuotePdfQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="renderer">The quote PDF renderer.</param>
public sealed class DownloadPortalQuotePdfQueryHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    PortalQuotePdfRenderer renderer)
    : IRequestHandler<DownloadPortalQuotePdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadPortalQuotePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalPdfFileDto> HandleCoreAsync(DownloadPortalQuotePdfQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(request.QuoteId, cancellationToken).ConfigureAwait(false);
        if (quote is null || quote.ContactId != session.ContactId || string.Equals(quote.Status, QuoteStatus.Draft, StringComparison.Ordinal))
        {
            throw PortalErrors.ResourceNotFound("Quote not found.");
        }

        _ = await tokenService.LogActivityAsync(
            session,
            "quote_pdf_downloaded",
            subjectType: "quote",
            subjectId: quote.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await renderer.RenderAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
