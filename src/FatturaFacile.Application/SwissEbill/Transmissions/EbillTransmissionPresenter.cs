// <copyright file="EbillTransmissionPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Builds the transmission representations.
/// </summary>
public static class EbillTransmissionPresenter
{
    /// <summary>
    /// Presents a transmission without its relations.
    /// </summary>
    /// <param name="transmission">The transmission.</param>
    /// <returns>The representation.</returns>
    public static EbillTransmissionDto Present(EbillTransmission transmission)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return new EbillTransmissionDto
        {
            Id = transmission.Id,
            InvoiceId = transmission.InvoiceId,
            ContactId = transmission.ContactId,
            SupersedesId = transmission.SupersedesId,
            Status = transmission.Status,
            ChannelType = transmission.ChannelType,
            AttemptCount = transmission.AttemptCount,
            BillerId = transmission.BillerId,
            IssuerSettingId = transmission.IssuerSettingId,
            RecipientId = transmission.RecipientId,
            SixTransactionId = transmission.SixTransactionId,
            SubmissionTimestamp = transmission.SubmissionTimestamp,
            DeliveredAt = transmission.DeliveredAt,
            ApprovedAt = transmission.ApprovedAt,
            ScheduledPaymentDate = transmission.ScheduledPaymentDate,
            RejectedAt = transmission.RejectedAt,
            RejectionCode = transmission.RejectionCode,
            RejectionReason = transmission.RejectionReason,
            ErrorCode = transmission.ErrorCode,
            ErrorDetails = transmission.ErrorDetails,
            NextRetryAt = transmission.NextRetryAt,
            PaidAt = transmission.PaidAt,
            Camt054EntryId = transmission.Camt054EntryId,
            SettlementValueDate = transmission.SettlementValueDate,
            SettledAmount = transmission.SettledAmount,
            AmountDiscrepancy = transmission.AmountDiscrepancy,
            CancelledAt = transmission.CancelledAt,
            InvoiceAmount = transmission.InvoiceAmount,
            Currency = transmission.Currency,
            EbinterfaceVersion = transmission.EbinterfaceVersion,
            XmlSha256 = transmission.XmlSha256,
            PdfSha256 = transmission.PdfSha256,
            PdfSizeBytes = transmission.PdfSizeBytes,
            CanCancel = EbillTransmissionStatuses.CanTransition(transmission.Status, EbillTransmissionStatuses.Cancelled),
            CanRetry = string.Equals(transmission.Status, EbillTransmissionStatuses.FailedTechnical, StringComparison.Ordinal),
            CanRevise = string.Equals(transmission.Status, EbillTransmissionStatuses.RejectedByDebtor, StringComparison.Ordinal)
                || string.Equals(transmission.Status, EbillTransmissionStatuses.Cancelled, StringComparison.Ordinal),
            CreatedAt = transmission.CreatedAt,
        };
    }

    /// <summary>
    /// Presents the timeline of a transmission.
    /// </summary>
    /// <param name="events">The events, in any order.</param>
    /// <returns>The events, oldest first.</returns>
    public static IReadOnlyList<EbillTransmissionEventDto> Timeline(IEnumerable<EbillTransmissionEvent> events)
    {
        ArgumentNullException.ThrowIfNull(events);
        return
        [
            .. events
                .OrderBy(e => e.OccurredAt)
                .ThenBy(e => e.CreatedAt)
                .ThenBy(e => e.Id)
                .Select(e => new EbillTransmissionEventDto(e.Id, e.EventType, e.FromStatus, e.ToStatus, e.Source, e.GatewayEventId, e.OccurredAt, e.Details)),
        ];
    }
}
