// <copyright file="DownloadMagicLinkInvoicePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="DownloadMagicLinkInvoicePdfQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="renderer">The invoice PDF renderer.</param>
public sealed class DownloadMagicLinkInvoicePdfQueryHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    PortalInvoicePdfRenderer renderer)
    : IRequestHandler<DownloadMagicLinkInvoicePdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadMagicLinkInvoicePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalPdfFileDto> HandleCoreAsync(DownloadMagicLinkInvoicePdfQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(accessToken, "App\\Models\\Invoice", nameof(Invoice), "invoice");

        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is null || invoice.ContactId != accessToken.ContactId || (scopedId is { } id && invoice.Id != id))
        {
            throw PortalErrors.ResourceNotFound("Invoice not found.");
        }

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "invoice_downloaded",
            subjectType: "invoice",
            subjectId: invoice.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await renderer.RenderAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
