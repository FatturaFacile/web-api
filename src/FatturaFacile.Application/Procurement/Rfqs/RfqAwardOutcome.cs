// <copyright file="RfqAwardOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Settles the invitations of an awarded RFQ: winners are marked awarded (fully or partially), the others not awarded, and the
/// matching notices are prepared (Laravel "AwardRfqHandler").
/// </summary>
/// <param name="invitations">The invitation repository.</param>
/// <param name="noticeFactory">The notice factory.</param>
/// <param name="workspace">The RFQ workspace.</param>
public sealed class RfqAwardOutcome(IRepository<RfqInvitation> invitations, RfqNoticeFactory noticeFactory, RfqWorkspace workspace)
{
    /// <summary>
    /// Settles the invitations.
    /// </summary>
    /// <param name="rfq">The awarded RFQ.</param>
    /// <param name="winners">The items each winning supplier won.</param>
    /// <param name="orderNumbers">The numbers of the orders generated for each winning supplier.</param>
    /// <param name="isSplit">Whether the award is split.</param>
    /// <param name="lineCount">The number of lines of the RFQ.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The award and regret notices to send.</returns>
    public Task<IReadOnlyList<RfqNotice>> SettleAsync(
        Rfq rfq,
        IReadOnlyDictionary<Guid, IReadOnlyList<AwardedItem>> winners,
        IReadOnlyDictionary<Guid, IReadOnlyList<string>> orderNumbers,
        bool isSplit,
        int lineCount,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(winners);
        ArgumentNullException.ThrowIfNull(orderNumbers);
        return SettleCoreAsync(rfq, winners, orderNumbers, isSplit, lineCount, cancellationToken);
    }

    private async Task<IReadOnlyList<RfqNotice>> SettleCoreAsync(
        Rfq rfq,
        IReadOnlyDictionary<Guid, IReadOnlyList<AwardedItem>> winners,
        IReadOnlyDictionary<Guid, IReadOnlyList<string>> orderNumbers,
        bool isSplit,
        int lineCount,
        CancellationToken cancellationToken)
    {
        var notices = new List<RfqNotice>();
        var rows = await invitations.ListAsync(i => i.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        foreach (var invitation in rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id))
        {
            RfqNotice? notice;
            if (winners.TryGetValue(invitation.SupplierId, out var won))
            {
                var partial = isSplit && (won.Count < lineCount || winners.Count > 1);
                invitation.MarkOutcome(partial ? InvitationStatuses.AwardedPartial : InvitationStatuses.AwardedFull, workspace.UtcNow);
                var extras = new RfqNoticeExtras { IsPartialAward = partial, PurchaseOrderNumbers = orderNumbers.GetValueOrDefault(invitation.SupplierId, []) };
                notice = await noticeFactory.BuildAsync(rfq, invitation, RfqNoticeKind.Awarded, extras, cancellationToken).ConfigureAwait(false);
            }
            else if (!StatusMatch.Is(invitation.Status, InvitationStatuses.Declined))
            {
                invitation.MarkOutcome(InvitationStatuses.NotAwarded, workspace.UtcNow);
                notice = await noticeFactory.BuildAsync(rfq, invitation, RfqNoticeKind.Regret, new RfqNoticeExtras(), cancellationToken).ConfigureAwait(false);
            }
            else
            {
                continue;
            }

            invitations.Update(invitation);
            if (notice is not null)
            {
                notices.Add(notice);
            }
        }

        return notices;
    }
}
