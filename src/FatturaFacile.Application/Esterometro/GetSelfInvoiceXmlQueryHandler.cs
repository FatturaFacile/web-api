// <copyright file="GetSelfInvoiceXmlQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="GetSelfInvoiceXmlQuery"/>.</summary>
/// <param name="finder">The finder.</param>
public sealed class GetSelfInvoiceXmlQueryHandler(SelfInvoiceFinder finder) : IRequestHandler<GetSelfInvoiceXmlQuery, SelfInvoiceXmlFileDto>
{
    /// <inheritdoc/>
    public Task<SelfInvoiceXmlFileDto> Handle(GetSelfInvoiceXmlQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SelfInvoiceXmlFileDto> HandleCoreAsync(GetSelfInvoiceXmlQuery request, CancellationToken cancellationToken)
    {
        var invoice = await finder.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrEmpty(invoice.XmlContent))
        {
            throw EsterometroErrors.XmlNotAvailable();
        }

        var name = string.IsNullOrWhiteSpace(invoice.SdiFilename) ? invoice.DocumentNumber + ".xml" : invoice.SdiFilename;
        return new SelfInvoiceXmlFileDto(name, Encoding.UTF8.GetBytes(invoice.XmlContent));
    }
}
