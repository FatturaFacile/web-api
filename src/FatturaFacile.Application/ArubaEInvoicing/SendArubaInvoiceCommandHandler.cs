// <copyright file="SendArubaInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Application.Sdi.Xml;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>
/// Handles <see cref="SendArubaInvoiceCommand"/>: the company must send through Aruba; the invoice goes through the transmitter of the SDI
/// module, which checks it, claims it and records the envelope, and Aruba keeps a transmission of it from then on.
/// </summary>
/// <param name="loader">Reads the invoice.</param>
/// <param name="sdiGateway">The SDI channel.</param>
/// <param name="transmitter">Sends the invoice.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="storage">The file storage.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a transmission.")]
public sealed class SendArubaInvoiceCommandHandler(
    FatturaPaSourceLoader loader,
    ISdiGateway sdiGateway,
    SdiInvoiceTransmitter transmitter,
    IRepository<ArubaTransmission> transmissions,
    ArubaFileStorage storage,
    ArubaTransmissionPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SendArubaInvoiceCommand, ArubaTransmissionDto>
{
    /// <inheritdoc/>
    public Task<ArubaTransmissionDto> Handle(SendArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ArubaTransmissionDto> HandleCoreAsync(SendArubaInvoiceCommand request, CancellationToken cancellationToken)
    {
        var source = await loader.LoadAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(sdiGateway.ChannelFor(source.Tenant), SdiChannels.Aruba, StringComparison.Ordinal))
        {
            throw ArubaErrors.ChannelNotSelected();
        }

        var outcome = await transmitter.SendAsync(source, cancellationToken).ConfigureAwait(false);
        var metadata = outcome.Metadata;
        var invoice = source.Invoice;
        var now = clock.UtcNow;
        var transmission = new ArubaTransmission
        {
            Direction = ArubaDirections.Out,
            ArubaId = metadata.SdiIdentifier,
            Filename = metadata.FileName ?? string.Empty,
            Status = ArubaInvoiceStatuses.Processing,
            DocType = metadata.TransmissionFormat,
            InvoiceType = source.DocumentType,
            SenderDescription = source.Tenant.Name,
            SenderVatCode = source.Tenant.VatNumber,
            SenderFiscalCode = source.Tenant.FiscalCode,
            ReceiverDescription = source.Contact.DisplayName,
            ReceiverVatCode = source.Contact.VatNumber,
            ReceiverFiscalCode = source.Contact.FiscalCode,
            InvoiceNumber = invoice.InvoiceNumber,
            InvoiceDate = invoice.Date,
            TotalDocument = invoice.TotalGross,
            Source = ArubaTransmissionSources.Upload,
            InvoiceId = invoice.Id,
            ArubaCreatedAt = now,
            ArubaUpdatedAt = now,
            LastSyncedAt = now,
        };
        transmission.XmlPath = await storage.SaveAsync("invoices", $"{transmission.Id:N}.xml", Encoding.UTF8.GetBytes(metadata.XmlContent ?? string.Empty), cancellationToken).ConfigureAwait(false);
        await transmissions.AddAsync(transmission, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return presenter.Present(transmission);
    }
}
