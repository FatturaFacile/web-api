// <copyright file="PreviewArubaTransmissionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="PreviewArubaTransmissionQuery"/>: the XML file (plain or signed) is shown by the FatturaPA renderer of the SDI module.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="documents">The reader of the invoice files.</param>
/// <param name="envelope">Opens signed files.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PreviewArubaTransmissionQueryHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    ArubaDocumentReader documents,
    IP7mReader envelope,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PreviewArubaTransmissionQuery, string>
{
    /// <inheritdoc/>
    public Task<string> Handle(PreviewArubaTransmissionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<string> HandleCoreAsync(PreviewArubaTransmissionQuery request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, request.Direction, cancellationToken).ConfigureAwait(false);
        var hadFile = transmission.XmlPath is not null;
        var file = await documents.XmlAsync(transmission, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.DocumentUnavailable();
        if (!hadFile)
        {
            transmissions.Update(transmission);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return FatturaPaHtmlRenderer.Render(envelope.Open(file).Xml);
    }
}
