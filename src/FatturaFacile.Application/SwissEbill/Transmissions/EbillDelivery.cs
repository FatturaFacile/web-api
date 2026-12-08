// <copyright file="EbillDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Hands a queued transmission to the gateway within the request (Laravel "EbillDeliveryService"; there is no job queue,
/// so one attempt is made and any failure leaves the transmission "failed_technical", ready for a manual retry).
/// </summary>
/// <param name="settings">The issuers.</param>
/// <param name="gateways">The gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EbillDelivery(
    EbillSettingStore settings,
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    IRepository<Invoice> invoices,
    EbillTransmissionLifecycle lifecycle,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Delivers a transmission that was saved as queued, and saves the outcome. The cancellation of the request is not
    /// observed: once the gateway may hold the invoice, the outcome has to be recorded.
    /// </summary>
    /// <param name="transmission">The tracked transmission.</param>
    /// <returns>A task that completes when the outcome is saved.</returns>
    public Task DeliverAsync(EbillTransmission transmission)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return DeliverCoreAsync(transmission);
    }

    private async Task DeliverCoreAsync(EbillTransmission transmission)
    {
        var none = CancellationToken.None;
        var setting = await settings.FindForTransmissionAsync(transmission.IssuerSettingId, none).ConfigureAwait(false);
        if (setting is null)
        {
            await FailAsync(transmission, EbillErrors.NotConfigured, "The eBill settings of the company are gone.", httpStatus: null).ConfigureAwait(false);
            return;
        }

        var invoice = await invoices.GetByIdAsync(transmission.InvoiceId, none).ConfigureAwait(false);
        transmission.RecordAttempt();
        EbillReceipt receipt;
        try
        {
            receipt = await gateways.For(setting.Provider).SubmitAsync(
                EbillGatewayTarget.From(setting, secrets),
                new EbillSubmission(
                    transmission.IdempotencyKey,
                    transmission.BillerId,
                    transmission.RecipientId,
                    transmission.ChannelType ?? EbillChannelTypes.B2cPrivate,
                    invoice?.InvoiceNumber ?? string.Empty,
                    transmission.XmlPayload ?? string.Empty,
                    transmission.XmlSha256 ?? string.Empty),
                none).ConfigureAwait(false);
        }
        catch (EbillGatewayException exception)
        {
            await FailAsync(transmission, exception.GatewayCode ?? EbillErrors.GatewayError, exception.Message, exception.GatewayStatus).ConfigureAwait(false);
            return;
        }
        catch (BusinessRuleViolationException exception)
        {
            await FailAsync(transmission, exception.Code, exception.Message, httpStatus: null).ConfigureAwait(false);
            return;
        }

        transmission.RecordReceipt(receipt.TransactionId, receipt.SubmittedAt);
        await lifecycle.TransitionAsync(
            transmission,
            EbillTransmissionStatuses.Transmitted,
            EbillEventSources.System,
            new EbillTransitionNote
            {
                Details = EbillDetails.Of(("six_transaction_id", receipt.TransactionId), ("attempt", transmission.AttemptCount)),
                At = receipt.SubmittedAt,
            },
            none).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(none).ConfigureAwait(false);
    }

    private async Task FailAsync(EbillTransmission transmission, string code, string message, int? httpStatus)
    {
        transmission.RecordError(code, message);
        await lifecycle.TransitionAsync(
            transmission,
            EbillTransmissionStatuses.FailedTechnical,
            EbillEventSources.System,
            new EbillTransitionNote { Details = EbillDetails.Of(("error_code", code), ("http_status", httpStatus), ("attempt", transmission.AttemptCount)) },
            CancellationToken.None).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
    }
}
