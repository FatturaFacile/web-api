// <copyright file="DownloadPortalInvoiceXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="DownloadPortalInvoiceXmlQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="sdiMetadata">The SDI invoice metadata repository.</param>
public sealed class DownloadPortalInvoiceXmlQueryHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    IRepository<SdiInvoiceMetadata> sdiMetadata)
    : IRequestHandler<DownloadPortalInvoiceXmlQuery, PortalXmlFileDto>
{
    /// <inheritdoc/>
    public Task<PortalXmlFileDto> Handle(DownloadPortalInvoiceXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalXmlFileDto> HandleCoreAsync(DownloadPortalInvoiceXmlQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is null || invoice.ContactId != session.ContactId)
        {
            throw PortalErrors.ResourceNotFound("Invoice not found.");
        }

        var metadataRows = await sdiMetadata.ListAsync(m => m.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        var metadata = metadataRows.FirstOrDefault();
        if (metadata is null || string.IsNullOrWhiteSpace(metadata.XmlContent))
        {
            throw PortalErrors.XmlNotAvailable();
        }

        _ = await tokenService.LogActivityAsync(
            session,
            "invoice_xml_downloaded",
            subjectType: "invoice",
            subjectId: invoice.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var rawName = string.IsNullOrWhiteSpace(metadata.FileName) ? $"invoice-{invoice.InvoiceNumber}.xml" : metadata.FileName;
        var fileName = PortalPrintTemplateSupport.SanitizeFileName(rawName);
        return new PortalXmlFileDto(Encoding.UTF8.GetBytes(metadata.XmlContent), "application/xml", fileName);
    }
}
