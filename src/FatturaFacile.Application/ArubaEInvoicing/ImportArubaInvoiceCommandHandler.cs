// <copyright file="ImportArubaInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="ImportArubaInvoiceCommand"/>: the XML file (plain or signed) of a received invoice is read by the supplier invoice
/// importer of the SDI module. An invoice that was imported is returned as it is; a file that cannot be imported (not an invoice, or addressed to another company) keeps the reason on the
/// transmission, which is returned with it.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="documents">The reader of the invoice files.</param>
/// <param name="envelope">Opens signed files.</param>
/// <param name="receiver">Registers the received invoices.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportArubaInvoiceCommandHandler(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    ArubaDocumentReader documents,
    IP7mReader envelope,
    PassiveInvoiceReceiver receiver,
    ArubaTransmissionPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportArubaInvoiceCommand, ArubaTransmissionDto>
{
    private const string SignedExtension = ".p7m";

    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(ImportArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string UnsignedName(string fileName) =>
        fileName.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase) ? fileName[..^SignedExtension.Length] : fileName;

    private async Task<ArubaTransmissionDto> HandleCoreAsync(ImportArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        var transmission = await finder.RequireAsync(request.Id, ArubaDirections.In, cancellationToken).ConfigureAwait(false);
        if (transmission.PassiveInvoiceId is null)
        {
            var file = await documents.XmlAsync(transmission, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.DocumentUnavailable();
            try
            {
                var opened = envelope.Open(file);
                var results = await receiver.ReceiveAsync(opened.Xml, UnsignedName(transmission.Filename), cancellationToken).ConfigureAwait(false);
                transmission.PassiveInvoiceId = results.FirstOrDefault()?.Invoice.Id;
                transmission.ImportedAt = clock.UtcNow;
                transmission.ImportError = null;
            }
            catch (BusinessRuleViolationException exception)
            {
                transmission.ImportError = exception.Message;
            }
            catch (RequestValidationException exception)
            {
                transmission.ImportError = exception.Errors.Values.SelectMany(messages => messages).FirstOrDefault() ?? exception.Message;
            }

            transmissions.Update(transmission);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentDetailAsync(transmission, cancellationToken).ConfigureAwait(false);
    }
}
