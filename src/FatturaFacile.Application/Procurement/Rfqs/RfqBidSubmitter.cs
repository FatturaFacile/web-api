// <copyright file="RfqBidSubmitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Saves or submits the bid of an invited supplier, whether it arrives through the invitation link or the supplier portal.
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="invitations">The invitations.</param>
/// <param name="writer">The bid writer.</param>
/// <param name="scoring">The scoring.</param>
public sealed class RfqBidSubmitter(
    RfqWorkspace workspace,
    IRepository<RfqInvitation> invitations,
    RfqBidWriter writer,
    RfqScoring scoring)
{
    /// <summary>Checks and stores the bid.</summary>
    /// <param name="session">The invited supplier.</param>
    /// <param name="request">The bid.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored bid.</returns>
    public Task<RfqBid> SubmitAsync(RfqPortalSession session, SubmitRfqBidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(request);
        return SubmitCoreAsync(session, request, cancellationToken);
    }

    private async Task<RfqBid> SubmitCoreAsync(RfqPortalSession session, SubmitRfqBidCommand request, CancellationToken cancellationToken)
    {
        var target = await writer.LoadAsync(session, cancellationToken).ConfigureAwait(false);
        var now = workspace.UtcNow;
        RfqBidRules.Check(session.Rfq, session.Invitation, request, target.Lines, target.Existing, now);
        var bid = await writer.WriteAsync(session, request, target.Lines, target.Existing, now, cancellationToken).ConfigureAwait(false);
        if (request.IsFinal)
        {
            session.Invitation.MarkBidSubmitted(now);
            invitations.Update(session.Invitation);
        }

        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        if (request.IsFinal)
        {
            _ = await scoring.SynchronizeAsync(session.Rfq, cancellationToken).ConfigureAwait(false);
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["supplier_id"] = session.Invitation.SupplierId,
            ["bid_id"] = bid.Id,
            ["status"] = bid.Status,
            ["total_landed_cost"] = bid.TotalLandedCost,
        };
        await workspace.RecordAsync(session.Rfq, request.IsFinal ? "bid_submitted" : "bid_draft_saved", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        return bid;
    }
}
