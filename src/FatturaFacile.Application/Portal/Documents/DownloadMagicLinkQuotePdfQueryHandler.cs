// <copyright file="DownloadMagicLinkQuotePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="DownloadMagicLinkQuotePdfQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="renderer">The quote PDF renderer.</param>
public sealed class DownloadMagicLinkQuotePdfQueryHandler(
    PortalTokenService tokenService,
    IRepository<Quote> quotes,
    PortalQuotePdfRenderer renderer)
    : IRequestHandler<DownloadMagicLinkQuotePdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadMagicLinkQuotePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalPdfFileDto> HandleCoreAsync(DownloadMagicLinkQuotePdfQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var quote = await PortalQuoteWorkflow.ResolveMagicLinkQuoteAsync(accessToken, quotes, cancellationToken).ConfigureAwait(false);

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "quote_pdf_downloaded",
            subjectType: "quote",
            subjectId: quote.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await renderer.RenderAsync(quote, cancellationToken).ConfigureAwait(false);
    }
}
