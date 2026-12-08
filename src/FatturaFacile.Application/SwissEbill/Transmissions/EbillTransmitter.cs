// <copyright file="EbillTransmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Payload;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Sends an issued invoice: pre-flight and payload first, then the stored transmission, then the delivery (Laravel
/// "TransmitInvoiceToEbillHandler").
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="loader">The invoice loader.</param>
/// <param name="builder">The payload builder.</param>
/// <param name="store">The transmission look-ups.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="delivery">The delivery.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EbillTransmitter(
    EbillSettingStore settings,
    EbillInvoiceLoader loader,
    EbillPayloadBuilder builder,
    EbillTransmissionStore store,
    EbillTransmissionLifecycle lifecycle,
    EbillDelivery delivery,
    IUnitOfWork unitOfWork)
{
    private const int SuffixLength = 12;
    private const string SuffixAlphabet = "abcdefghijklmnopqrstuvwxyz0123456789";

    /// <summary>
    /// Sends an invoice.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="issuer">The issuer, the default one when <see langword="null"/>.</param>
    /// <param name="supersedes">The transmission being revised.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new transmission with the outcome of its delivery.</returns>
    /// <exception cref="BusinessRuleViolationException">eBill is not enabled.</exception>
    /// <exception cref="ConflictException">The invoice has a live transmission, or the previous one cannot be revised.</exception>
    public async Task<EbillTransmission> SendAsync(Guid invoiceId, EbillSetting? issuer, EbillTransmission? supersedes, CancellationToken cancellationToken)
    {
        var setting = issuer ?? await settings.FindDefaultAsync(cancellationToken).ConfigureAwait(false);
        if (setting is not { EbillEnabled: true } || string.IsNullOrEmpty(setting.BillerId))
        {
            throw new BusinessRuleViolationException(EbillErrors.EbillDisabled, "Swiss eBill is not enabled for this company.");
        }

        var data = await loader.LoadAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        if (await store.HasActiveAsync(invoiceId, exceptId: null, cancellationToken).ConfigureAwait(false))
        {
            throw new ConflictException(EbillErrors.AlreadyTransmitted, "This invoice already has an active eBill transmission.");
        }

        if (supersedes is not null && (supersedes.InvoiceId != invoiceId || EbillTransmissionStatuses.IsActive(supersedes.Status)))
        {
            throw new ConflictException(EbillErrors.CannotRevise, "Only a rejected, failed or cancelled transmission can be revised.");
        }

        var key = $"inv-{invoiceId:D}-{RandomNumberGenerator.GetString(SuffixAlphabet, SuffixLength)}";

        // The payload is built and validated before anything is stored: an incomplete invoice leaves nothing behind.
        var payload = await builder.BuildAsync(data, setting, key, cancellationToken).ConfigureAwait(false);
        var transmission = new EbillTransmission(invoiceId, setting.Id, key, payload.BillerId, payload.RecipientId, data.Invoice.TotalGross, data.Invoice.Currency);
        transmission.Address(data.Invoice.ContactId, payload.ChannelType, supersedes?.Id);
        transmission.AttachPayload(payload.Version, payload.Xml, payload.XmlSha256, payload.PdfSha256, payload.PdfSizeBytes);
        await store.AddAsync(transmission, cancellationToken).ConfigureAwait(false);
        await lifecycle.PrepareAsync(transmission, cancellationToken).ConfigureAwait(false);
        await lifecycle.TransitionAsync(
            transmission,
            EbillTransmissionStatuses.Queued,
            EbillEventSources.User,
            supersedes is null ? null : new EbillTransitionNote { Details = EbillDetails.Of(("supersedes_id", supersedes.Id)) },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await delivery.DeliverAsync(transmission).ConfigureAwait(false);
        return transmission;
    }
}
