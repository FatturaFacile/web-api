// <copyright file="GetOaiInvoiceDocumentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiInvoiceDocumentCommand"/>.</summary>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetOaiInvoiceDocumentCommandHandler(OaiStore store, OaiGatewayClient gateway, OaiInvoices invoices, IUnitOfWork unitOfWork)
    : IRequestHandler<GetOaiInvoiceDocumentCommand, OaiFileDto>
{
    private const string XmlFormat = "xml";
    private const string XmlType = "application/xml";
    private const string PdfType = "application/pdf";

    /// <inheritdoc/>
    public Task<OaiFileDto> Handle(GetOaiInvoiceDocumentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiFileDto> HandleCoreAsync(GetOaiInvoiceDocumentCommand request, CancellationToken cancellationToken)
    {
        var row = await invoices.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var xml = string.Equals(request.Format, XmlFormat, StringComparison.OrdinalIgnoreCase);
        var type = xml ? XmlType : PdfType;
        var number = !string.IsNullOrEmpty(row.DocumentNumber) ? row.DocumentNumber : row.RemoteId ?? row.Id.ToString();
        var name = OaiText.FileSlug(number) + (xml ? ".xml" : ".pdf");
        if (xml && !string.IsNullOrEmpty(row.XmlPayload))
        {
            return new OaiFileDto(Encoding.UTF8.GetBytes(row.XmlPayload), type, name);
        }

        if (!string.Equals(row.Country, OaiCountries.Italy, StringComparison.Ordinal) || row.RemoteId is not { } remoteId)
        {
            throw OaiErrors.DocumentUnavailable();
        }

        var target = gateway.Open(await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.ItalianInvoiceDocument(remoteId, type), cancellationToken).ConfigureAwait(false);
        if (reply.Content.IsEmpty)
        {
            throw OaiErrors.DocumentUnavailable();
        }

        if (xml)
        {
            row.XmlPayload = Encoding.UTF8.GetString(reply.Content.Span);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new OaiFileDto(reply.Content, type, name);
    }
}
