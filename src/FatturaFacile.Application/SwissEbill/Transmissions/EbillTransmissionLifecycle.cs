// <copyright file="EbillTransmissionLifecycle.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SwissEbill.Common;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// Applies a status change: the transition guarded by the entity, the event of the trail and the summary on the invoice,
/// all saved together by the caller (Laravel "EbillTransmissionLifecycle").
/// </summary>
/// <param name="transmissions">The transmissions.</param>
/// <param name="events">The event trail.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class EbillTransmissionLifecycle(
    IRepository<EbillTransmission> transmissions,
    IRepository<EbillTransmissionEvent> events,
    IRepository<Invoice> invoices,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>The outcome of a notification that changed the status.</summary>
    public const string Applied = "applied";

    /// <summary>The outcome of a notification repeating the current status.</summary>
    public const string DuplicateState = "duplicate_state";

    /// <summary>The outcome of a notification older than the current status.</summary>
    public const string OutOfOrder = "ignored_out_of_order";

    /// <summary>
    /// Moves a transmission.
    /// </summary>
    /// <param name="transmission">The tracked transmission.</param>
    /// <param name="status">The new status.</param>
    /// <param name="source">Who caused the move.</param>
    /// <param name="note">The optional data of the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the change is staged.</returns>
    public Task TransitionAsync(EbillTransmission transmission, string status, string source, EbillTransitionNote? note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        return TransitionCoreAsync(transmission, status, source, note ?? new EbillTransitionNote(), cancellationToken);
    }

    /// <summary>
    /// Appends the "prepared" event of a new transmission.
    /// </summary>
    /// <param name="transmission">The new transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is staged.</returns>
    public Task PrepareAsync(EbillTransmission transmission, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        var entry = transmission.Event(
            "prepared",
            EbillEventSources.System,
            clock.UtcNow,
            to: EbillTransmissionStatuses.Draft,
            details: EbillDetails.Of(("xml_sha256", transmission.XmlSha256), ("pdf_sha256", transmission.PdfSha256)));
        return AppendAsync(entry, cancellationToken);
    }

    /// <summary>
    /// Appends an event to the trail.
    /// </summary>
    /// <param name="entry">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="gatewayEventId">The identifier of the gateway notification.</param>
    /// <returns>A task that completes when the event is staged.</returns>
    public Task AppendAsync(EbillTransmissionEvent entry, CancellationToken cancellationToken, string? gatewayEventId = null)
    {
        ArgumentNullException.ThrowIfNull(entry);
        entry.Sign(clock.UtcNow, currentUser.UserId, gatewayEventId);
        return events.AddAsync(entry, cancellationToken);
    }

    /// <summary>
    /// Applies a gateway notification, tolerating the disorder of an asynchronous network: a repeated or older state is
    /// acknowledged and ignored, an impossible move is a conflict so that the gateway delivers it again.
    /// </summary>
    /// <param name="transmission">The tracked transmission.</param>
    /// <param name="notification">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<string> ApplyAsync(EbillTransmission transmission, EbillNotification notification, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transmission);
        ArgumentNullException.ThrowIfNull(notification);
        return ApplyCoreAsync(transmission, notification, cancellationToken);
    }

    private static void Record(EbillTransmission transmission, EbillNotification notification)
    {
        if (string.Equals(notification.Type, EbillNotificationTypes.Approved, StringComparison.Ordinal))
        {
            transmission.RecordApproval(notification.ScheduledPaymentDate);
        }

        if (string.Equals(notification.Type, EbillNotificationTypes.Rejected, StringComparison.Ordinal))
        {
            transmission.RecordRejection(EbillRejectionCodes.FromGateway(notification.RejectionCode), notification.RejectionReason);
        }

        if (string.Equals(notification.Type, EbillNotificationTypes.Failed, StringComparison.Ordinal))
        {
            transmission.RecordError(notification.ErrorCode ?? "gateway_failure", notification.ErrorDetails);
        }

        if (string.Equals(notification.Type, EbillNotificationTypes.Settled, StringComparison.Ordinal))
        {
            transmission.RecordSettlement(notification.SettlementReference, DateOnly.FromDateTime(notification.OccurredAt));
        }
    }

    private async Task<string> ApplyCoreAsync(EbillTransmission transmission, EbillNotification notification, CancellationToken cancellationToken)
    {
        var target = EbillNotificationTypes.TargetStatus(notification.Type);
        var current = transmission.Status;
        if (string.Equals(current, target, StringComparison.Ordinal))
        {
            return DuplicateState;
        }

        if (!EbillTransmissionStatuses.CanTransition(current, target) && EbillTransmissionStatuses.Rank(current) >= EbillTransmissionStatuses.Rank(target))
        {
            return OutOfOrder;
        }

        var note = new EbillTransitionNote
        {
            Details = EbillDetails.Of(
                ("event_id", notification.EventId),
                ("type", notification.Type),
                ("six_transaction_id", notification.TransactionId),
                ("scheduled_payment_date", notification.ScheduledPaymentDate),
                ("rejection_code", notification.RejectionCode),
                ("rejection_reason", notification.RejectionReason),
                ("error_code", notification.ErrorCode),
                ("error_details", notification.ErrorDetails),
                ("settlement_reference", notification.SettlementReference)),
            At = notification.OccurredAt,
            GatewayEventId = notification.EventId,
        };
        await TransitionCoreAsync(transmission, target, EbillEventSources.GatewayWebhook, note, cancellationToken).ConfigureAwait(false);
        Record(transmission, notification);
        return Applied;
    }

    private async Task TransitionCoreAsync(EbillTransmission transmission, string status, string source, EbillTransitionNote note, CancellationToken cancellationToken)
    {
        var moment = note.At ?? clock.UtcNow;
        var entry = transmission.TransitionTo(status, source, moment, note.Details, note.EventType);
        await AppendAsync(entry, cancellationToken, note.GatewayEventId).ConfigureAwait(false);
        await SyncInvoiceAsync(transmission, moment, cancellationToken).ConfigureAwait(false);
    }

    private async Task SyncInvoiceAsync(EbillTransmission changed, DateTime at, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(changed.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is null)
        {
            return;
        }

        var latest = changed;
        if (changed.CreatedAt is { } createdAt)
        {
            var invoiceId = changed.InvoiceId;
            var changedId = changed.Id;
            var others = await transmissions.ListAsync(t => t.InvoiceId == invoiceId && t.Id != changedId, cancellationToken).ConfigureAwait(false);
            latest = others
                .Where(t => t.CreatedAt > createdAt || (t.CreatedAt == createdAt && t.Id.CompareTo(changedId) > 0))
                .OrderByDescending(t => t.CreatedAt)
                .ThenByDescending(t => t.Id)
                .FirstOrDefault() ?? changed;
        }

        invoice.RecordEbillDelivery(latest.Status, latest.Id, at);
    }
}
