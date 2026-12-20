// <copyright file="ArubaInvoiceImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Imports a received invoice as a supplier invoice, all or nothing: when the file is refused, everything the import had registered
/// (the supplier, the invoice, its lines and entries) is discarded before the reason is kept on the transmission, so a failed import
/// never leaves a supplier invoice behind.
/// </summary>
/// <param name="finder">The transmission finder.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="documents">The reader of the invoice files.</param>
/// <param name="envelope">Opens signed files.</param>
/// <param name="receiver">Registers the received invoices.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ArubaInvoiceImporter(
    ArubaTransmissionFinder finder,
    IRepository<ArubaTransmission> transmissions,
    ArubaDocumentReader documents,
    IP7mReader envelope,
    PassiveInvoiceReceiver receiver,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string SignedExtension = ".p7m";

    /// <summary>Imports a received invoice that was not imported yet; the changes are saved.</summary>
    /// <param name="transmission">The received invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transmission as it is stored; after a failed import it is a new instance, because the tracked state was discarded.</returns>
    /// <exception cref="EntityNotFoundException">The invoice file is neither stored nor available at Aruba.</exception>
    public Task<ArubaTransmission> ImportAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return ImportCoreAsync(transmission, cancellationToken);
    }

    private static string UnsignedName(string fileName) =>
        fileName.EndsWith(SignedExtension, StringComparison.OrdinalIgnoreCase) ? fileName[..^SignedExtension.Length] : fileName;

    private async Task<ArubaTransmission> ImportCoreAsync(ArubaTransmission transmission, CancellationToken cancellationToken)
    {
        if (transmission.PassiveInvoiceId is not null)
        {
            return transmission;
        }

        var file = await documents.XmlAsync(transmission, cancellationToken).ConfigureAwait(false) ?? throw ArubaErrors.DocumentUnavailable();
        var failure = await TryReceiveAsync(transmission, file, cancellationToken).ConfigureAwait(false);
        if (failure is null)
        {
            transmissions.Update(transmission);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return transmission;
        }

        var id = transmission.Id;
        unitOfWork.DiscardChanges();
        var stored = await finder.RequireAsync(id, direction: null, cancellationToken).ConfigureAwait(false);
        stored.ImportError = failure;
        transmissions.Update(stored);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return stored;
    }

    private async Task<string?> TryReceiveAsync(ArubaTransmission transmission, byte[] file, CancellationToken cancellationToken)
    {
        try
        {
            var opened = envelope.Open(file);
            var results = await receiver.ReceiveAsync(opened.Xml, UnsignedName(transmission.Filename), cancellationToken).ConfigureAwait(false);
            transmission.PassiveInvoiceId = results.FirstOrDefault()?.Invoice.Id;
            transmission.ImportedAt = clock.UtcNow;
            transmission.ImportError = null;
            return null;
        }
        catch (BusinessRuleViolationException exception)
        {
            return exception.Message;
        }
        catch (RequestValidationException exception)
        {
            return exception.Errors.Values.SelectMany(messages => messages).FirstOrDefault() ?? exception.Message;
        }
    }
}
