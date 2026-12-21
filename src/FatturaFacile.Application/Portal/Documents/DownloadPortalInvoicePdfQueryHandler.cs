// <copyright file="DownloadPortalInvoicePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="DownloadPortalInvoicePdfQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="renderer">The invoice PDF renderer.</param>
public sealed class DownloadPortalInvoicePdfQueryHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    PortalInvoicePdfRenderer renderer)
    : IRequestHandler<DownloadPortalInvoicePdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadPortalInvoicePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalPdfFileDto> HandleCoreAsync(DownloadPortalInvoicePdfQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is null || invoice.ContactId != session.ContactId)
        {
            throw PortalErrors.ResourceNotFound("Invoice not found.");
        }

        _ = await tokenService.LogActivityAsync(
            session,
            "invoice_downloaded",
            subjectType: "invoice",
            subjectId: invoice.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        return await renderer.RenderAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
