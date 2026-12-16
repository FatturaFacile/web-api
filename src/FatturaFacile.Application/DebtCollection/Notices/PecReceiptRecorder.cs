// <copyright file="PecReceiptRecorder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>
/// The acceptance (ricevuta di accettazione) and delivery (ricevuta di consegna) receipts of a certified e-mail notice. A delivery
/// receipt marks the notice delivered; a failed-delivery or refused-acceptance receipt marks it failed (Laravel "ReceiptService").
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="notices">The notices.</param>
/// <param name="history">The history.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PecReceiptRecorder(
    IRepository<DunningPecReceipt> receipts,
    IRepository<DunningNotice> notices,
    DunningHistory history,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Records a receipt on a notice.</summary>
    /// <param name="notice">The notice; it must have been sent by PEC.</param>
    /// <param name="receipt">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the receipt is saved.</returns>
    public Task RecordAsync(DunningNotice notice, PecReceiptInput receipt, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(notice);
        ArgumentNullException.ThrowIfNull(receipt);
        return RecordCoreAsync(notice, receipt, cancellationToken);
    }

    private static bool Fails(string kind) =>
        string.Equals(kind, PecReceiptKinds.DeliveryFailed, StringComparison.Ordinal) || string.Equals(kind, PecReceiptKinds.NotAccepted, StringComparison.Ordinal);

    private async Task RecordCoreAsync(DunningNotice notice, PecReceiptInput receipt, CancellationToken cancellationToken)
    {
        if (!string.Equals(notice.Channel, DunningChannels.Pec, StringComparison.Ordinal) || string.Equals(notice.Status, DunningNoticeStatuses.Draft, StringComparison.Ordinal))
        {
            throw DebtNoticeErrors.ReceiptNotAllowed();
        }

        if (await receipts.AnyAsync(r => r.NoticeId == notice.Id && r.Kind == receipt.Kind, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var row = new DunningPecReceipt { NoticeId = notice.Id, Kind = receipt.Kind, MessageId = receipt.MessageId, ReceivedAt = receipt.ReceivedAt ?? clock.UtcNow, Notes = receipt.Notes };
        await receipts.AddAsync(row, cancellationToken).ConfigureAwait(false);
        if (string.Equals(receipt.Kind, PecReceiptKinds.Delivery, StringComparison.Ordinal))
        {
            notice.Status = DunningNoticeStatuses.Delivered;
            notices.Update(notice);
            await RecordEventAsync(notice, "notice_delivered", new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = notice.Number }, withAmount: true, cancellationToken).ConfigureAwait(false);
        }
        else if (Fails(receipt.Kind))
        {
            notice.Status = DunningNoticeStatuses.Failed;
            notice.Error = receipt.Kind;
            notices.Update(notice);
        }

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = receipt.Kind, ["message_id"] = receipt.MessageId, ["number"] = notice.Number };
        await RecordEventAsync(notice, "receipt_registered", details, withAmount: false, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private Task RecordEventAsync(DunningNotice notice, string name, IReadOnlyDictionary<string, object?> payload, bool withAmount, CancellationToken cancellationToken) =>
        history.RecordAsync(
            new DunningHistoryEntry(notice.CustomerId, name, "notice", notice.Id, notice.Level, withAmount ? notice.Total : null, withAmount ? notice.Currency : null, payload),
            cancellationToken);
}
