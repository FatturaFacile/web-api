// <copyright file="ImportArubaInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="ImportArubaInvoiceCommand"/>: the XML file (plain or signed) of a received invoice is read by the supplier invoice
/// importer of the SDI module, all or nothing (see <see cref="ArubaInvoiceImporter"/>). An invoice that was imported is returned as it is; a file that
/// cannot be imported (not an invoice, or addressed to another company) keeps the reason on the transmission, which is returned with it, and
/// leaves no supplier invoice behind.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="importer">Imports the invoice.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ImportArubaInvoiceCommandHandler(ArubaTransmissionFinder finder, ArubaInvoiceImporter importer, ArubaTransmissionPresenter presenter)
    : IRequestHandler<ImportArubaInvoiceCommand, ArubaTransmissionDto>
{
    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(ImportArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(ImportArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, ArubaDirections.In, cancellationToken).ConfigureAwait(false);
        var stored = await importer.ImportAsync(transmission, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentDetailAsync(stored, cancellationToken).ConfigureAwait(false);
    }
}
