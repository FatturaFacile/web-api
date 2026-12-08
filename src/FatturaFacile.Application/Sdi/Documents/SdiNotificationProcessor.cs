// <copyright file="SdiNotificationProcessor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Sdi.Documents;

/// <summary>
/// Applies an SDI receipt to an envelope: stores it in the history and drives the lifecycle. Idempotent per envelope,
/// type and message identifier. A late or out-of-order receipt is kept and leaves the status unchanged.
/// </summary>
/// <param name="notifications">The receipts.</param>
/// <param name="files">The file store.</param>
/// <param name="clock">The clock.</param>
public sealed class SdiNotificationProcessor(IRepository<SdiReceiptNotification> notifications, ISdiFileStore files, IDateTimeProvider clock)
{
    /// <summary>The calendar days the sender has to correct and resubmit a rejected file.</summary>
    public const int ResubmissionDays = 5;

    /// <summary>
    /// Processes a receipt.
    /// </summary>
    /// <param name="document">The tracked envelope.</param>
    /// <param name="type">The receipt code.</param>
    /// <param name="xml">The receipt.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>A task completing when the receipt is applied.</returns>
    public Task ProcessAsync(FpaDocument document, string type, string xml, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(xml);
        return ProcessCoreAsync(document, type, xml, cancellationToken);
    }

    private static void Apply(FpaDocument document, string type, SdiReceipt receipt, DateTime now)
    {
        if (string.Equals(type, SdiNotificationTypes.Ns, StringComparison.Ordinal))
        {
            document.Reject(now, now.AddDays(ResubmissionDays), SdiReceiptError.ToJson(receipt.Errors));
            return;
        }

        var status = type switch
        {
            SdiNotificationTypes.Rc => FpaStatuses.Delivered,
            SdiNotificationTypes.Mc => FpaStatuses.Undelivered,
            SdiNotificationTypes.Ne => string.Equals(receipt.Outcome, "EC02", StringComparison.Ordinal) ? FpaStatuses.PaRejected : FpaStatuses.PaAccepted,
            SdiNotificationTypes.Dt => FpaStatuses.DeadlinePassed,
            SdiNotificationTypes.At => FpaStatuses.TransmittedAttested,
            _ => null,
        };
        if (status is not null)
        {
            _ = document.TryTransition(status);
        }
    }

    private async Task ProcessCoreAsync(FpaDocument document, string type, string xml, CancellationToken cancellationToken)
    {
        var receipt = SdiReceipt.Parse(xml);
        if (receipt.MessageId is { } messageId
            && await notifications
                .AnyAsync(n => n.FpaDocumentId == document.Id && n.NotificationType == type && n.SdiMessageId == messageId, cancellationToken)
                .ConfigureAwait(false))
        {
            return;
        }

        var now = clock.UtcNow;
        var path = string.Create(CultureInfo.InvariantCulture, $"sdi/{document.TenantId}/{document.Id}/{type}_{now:yyyyMMddHHmmssffffff}.xml");
        await files.SaveAsync(path, xml, cancellationToken).ConfigureAwait(false);

        var notification = new SdiReceiptNotification(document.Id, type);
        notification.AssignTenant(document.TenantId);
        notification.SetContent(
            receipt.SdiIdentifier ?? document.SdiIdentifier,
            receipt.MessageId,
            receipt.Outcome,
            receipt.Errors.Count == 0 ? null : SdiReceiptError.ToJson(receipt.Errors));
        notification.MarkProcessed(path, now);
        await notifications.AddAsync(notification, cancellationToken).ConfigureAwait(false);
        Apply(document, type, receipt, now);
    }
}
