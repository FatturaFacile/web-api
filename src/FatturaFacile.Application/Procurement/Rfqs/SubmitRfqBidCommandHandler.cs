// <copyright file="SubmitRfqBidCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="SubmitRfqBidCommand"/> (Laravel "SubmitExternalSupplierBidHandler").
/// </summary>
/// <param name="access">The portal access rule.</param>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="writer">The bid writer.</param>
/// <param name="scoring">The bid scoring.</param>
/// <param name="bids">The bid repository.</param>
/// <param name="bidAssembler">The bid assembler.</param>
public sealed class SubmitRfqBidCommandHandler(
    RfqPortalAccess access,
    RfqWorkspace workspace,
    IRepository<RfqInvitation> invitations,
    RfqBidWriter writer,
    RfqScoring scoring,
    IRepository<RfqBid> bids,
    RfqBidAssembler bidAssembler)
    : IRequestHandler<SubmitRfqBidCommand, RfqBidDto>
{
    /// <inheritdoc/>
    public Task<RfqBidDto> Handle(SubmitRfqBidCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqBidDto> HandleCoreAsync(SubmitRfqBidCommand request, CancellationToken cancellationToken)
    {
        var session = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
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
        var current = await bids.GetByIdAsync(bid.Id, cancellationToken).ConfigureAwait(false) ?? bid;
        return await bidAssembler.PresentAsync(current, cancellationToken).ConfigureAwait(false);
    }
}
