// <copyright file="NoticeDispatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dispatch;

/// <summary>
/// Sends one notice on its channel and records the outcome on the notice and in the customer history. E-mail, SMS and WhatsApp go through
/// the <see cref="IDunningNoticeTransport"/> (the PDF attached to the e-mail), PEC goes through it too and keeps the Message-ID to match the
/// receipts, and for registered mail the print package (PDF) is the dispatch: the notice is marked sent once it is rendered. A delivery
/// failure never throws: the notice becomes failed with the error, so a batch carries on with the others (Laravel "DispatchService").
/// </summary>
/// <param name="transport">The transport.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="contacts">The customers.</param>
/// <param name="notices">The notices.</param>
/// <param name="history">The history.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NoticeDispatcher(
    IDunningNoticeTransport transport,
    NoticePdfRenderer renderer,
    IRepository<Contact> contacts,
    IRepository<DunningNotice> notices,
    DunningHistory history,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const int ErrorLength = 1000;
    private const int HistoryErrorLength = 300;

    /// <summary>Sends a notice and saves the outcome.</summary>
    /// <param name="notice">The notice; it must be a draft, queued or failed.</param>
    /// <param name="channel">The channel, or <see langword="null"/> for the one of the notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the notice is saved.</returns>
    public Task SendAsync(DunningNotice notice, string? channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        return SendCoreAsync(notice, channel, cancellationToken);
    }

    private static string Truncate(string text, int length) => text.Length <= length ? text : text[..length];

    private static string ShortText(DunningNotice notice) =>
        $"{notice.Subject} - {notice.Number} - {notice.Currency} {NoticePdfRenderer.Swiss(notice.Total)} - {notice.NewDueDate?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}".Trim();

    private async Task SendCoreAsync(DunningNotice notice, string? channel, CancellationToken cancellationToken)
    {
        if (!DunningNoticeStatuses.Sendable.Contains(notice.Status, StringComparer.Ordinal))
        {
            throw DebtNoticeErrors.NoticeNotSendable();
        }

        var wanted = channel ?? notice.Channel;
        if (!DunningChannels.All.Contains(wanted, StringComparer.Ordinal))
        {
            throw DebtNoticeErrors.InvalidChannel(wanted);
        }

        notice.Channel = wanted;
        notice.Attempts++;
        var outcome = await TransmitAsync(notice, wanted, cancellationToken).ConfigureAwait(false);
        if (outcome.Succeeded)
        {
            notice.Status = DunningNoticeStatuses.Sent;
            notice.SentAt = clock.UtcNow;
            notice.Error = null;
            notice.PecMessageId = outcome.MessageId ?? notice.PecMessageId;
            await RecordAsync(notice, string.Equals(notice.Kind, DunningNoticeKinds.MessaInMora, StringComparison.Ordinal) ? "messa_in_mora_sent" : "notice_sent", new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel"] = wanted, ["number"] = notice.Number }, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var error = outcome.Error ?? string.Empty;
            notice.Status = DunningNoticeStatuses.Failed;
            notice.Error = Truncate(error, ErrorLength);
            await RecordAsync(notice, "notice_failed", new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel"] = wanted, ["error"] = Truncate(error, HistoryErrorLength) }, cancellationToken).ConfigureAwait(false);
        }

        notices.Update(notice);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private Task RecordAsync(DunningNotice notice, string name, IReadOnlyDictionary<string, object?> payload, CancellationToken cancellationToken) =>
        history.RecordAsync(new DunningHistoryEntry(notice.CustomerId, name, "notice", notice.Id, notice.Level, notice.Total, notice.Currency, payload), cancellationToken);

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A delivery failure must never abort a batch: it is recorded on the notice.")]
    private async Task<DunningDeliveryResult> TransmitAsync(DunningNotice notice, string channel, CancellationToken cancellationToken)
    {
        try
        {
            var contact = await contacts.GetByIdAsync(notice.CustomerId, cancellationToken).ConfigureAwait(false);
            if (contact is null)
            {
                return DunningDeliveryResult.Failed("The customer was not found.");
            }

            if (string.Equals(channel, DunningChannels.RegisteredMail, StringComparison.Ordinal))
            {
                // The print package is produced on demand (GET notices/{id}/pdf and /export); posting it is done by the user.
                _ = await renderer.RenderAsync(notice, cancellationToken).ConfigureAwait(false);
                return DunningDeliveryResult.Delivered();
            }

            var recipient = channel switch
            {
                DunningChannels.Email => contact.Email,
                DunningChannels.Pec => contact.Pec,
                _ => contact.Phone,
            };
            if (string.IsNullOrWhiteSpace(recipient))
            {
                return DunningDeliveryResult.Failed(string.Equals(channel, DunningChannels.Pec, StringComparison.Ordinal) ? "The customer has no PEC address." : "The customer has no address for this channel.");
            }

            var attached = string.Equals(channel, DunningChannels.Email, StringComparison.Ordinal) || string.Equals(channel, DunningChannels.Pec, StringComparison.Ordinal);
            var pdf = attached ? await renderer.RenderAsync(notice, cancellationToken).ConfigureAwait(false) : [];
            var delivery = new DunningDelivery(
                notice.Id,
                channel,
                recipient.Trim(),
                notice.Subject,
                attached ? notice.Body ?? string.Empty : ShortText(notice),
                notice.Locale,
                attached ? notice.Number + ".pdf" : null,
                pdf);
            return await transport.DeliverAsync(delivery, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return DunningDeliveryResult.Failed(exception.Message);
        }
    }
}
