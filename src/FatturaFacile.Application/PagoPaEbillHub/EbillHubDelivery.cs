// <copyright file="EbillHubDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>
/// Hands a queued transmission to the gateway of its biller profile within the request. There is no job queue, so one attempt is
/// made and any failure leaves the transmission "failed_technical".
/// </summary>
/// <param name="gateways">The eBill gateways.</param>
/// <param name="secrets">The secret protector.</param>
/// <param name="lifecycle">The lifecycle.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EbillHubDelivery(
    IEbillGatewayResolver gateways,
    ISecretProtector secrets,
    EbillTransmissionLifecycle lifecycle,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Delivers a transmission that was saved as queued, and saves the outcome. The cancellation of the request is not observed:
    /// once the gateway may hold the invoice, the outcome has to be recorded.
    /// </summary>
    /// <param name="transmission">The tracked transmission.</param>
    /// <param name="profile">The biller profile that sends it.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <returns>A task that completes when the outcome is saved.</returns>
    public Task DeliverAsync(EbillTransmission transmission, EbillBillerProfile profile, string invoiceNumber)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(invoiceNumber);
        return DeliverCoreAsync(transmission, profile, invoiceNumber);
    }

    private async Task DeliverCoreAsync(EbillTransmission transmission, EbillBillerProfile profile, string invoiceNumber)
    {
        var none = CancellationToken.None;
        transmission.RecordAttempt();
        EbillReceipt receipt;
        try
        {
            receipt = await gateways.For(profile.Provider).SubmitAsync(
                EbillBillerConnection.Target(profile, secrets),
                new EbillSubmission(
                    transmission.IdempotencyKey,
                    transmission.BillerId,
                    transmission.RecipientId,
                    transmission.ChannelType ?? EbillChannelTypes.B2cPrivate,
                    invoiceNumber,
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
