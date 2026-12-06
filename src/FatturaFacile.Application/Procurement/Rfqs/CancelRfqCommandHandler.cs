// <copyright file="CancelRfqCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="CancelRfqCommand"/> (Laravel "CancelRfqHandler").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="sourcing">The requisition sourcing.</param>
/// <param name="noticeFactory">The notice factory.</param>
/// <param name="noticeSender">The notice sender.</param>
public sealed class CancelRfqCommandHandler(
    RfqWorkspace workspace,
    IRepository<RfqLine> lines,
    IRepository<RfqInvitation> invitations,
    RfqRequisitionSourcing sourcing,
    RfqNoticeFactory noticeFactory,
    RfqNoticeSender noticeSender)
    : IRequestHandler<CancelRfqCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(CancelRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(CancelRfqCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!RfqStatuses.CanBeCancelled(rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} cannot be cancelled.");
        }

        var previous = rfq.Status;
        var wasPublished = !StatusMatch.Is(previous, RfqStatuses.Draft);
        await ReleaseSourcesAsync(rfq, cancellationToken).ConfigureAwait(false);
        rfq.Cancel();
        workspace.Update(rfq);
        var reason = ProcurementInputs.Text(request.Reason);
        var notices = new List<RfqNotice>();
        foreach (var invitation in (await invitations.ListAsync(i => i.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.CreatedAt).ThenBy(i => i.Id))
        {
            invitation.SetTokenExpiry(workspace.UtcNow);
            invitations.Update(invitation);
            if (wasPublished
                && !StatusMatch.Is(invitation.Status, InvitationStatuses.Declined)
                && await noticeFactory.BuildAsync(rfq, invitation, RfqNoticeKind.Cancelled, new RfqNoticeExtras { Reason = reason }, cancellationToken).ConfigureAwait(false) is { } notice)
            {
                notices.Add(notice);
            }
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["previous_status"] = previous, ["status"] = RfqStatuses.Cancelled, ["reason"] = reason };
        await workspace.RecordAsync(rfq, "cancelled", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        await noticeSender.SendAsync(notices, cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Standard, cancellationToken).ConfigureAwait(false);
    }

    private async Task ReleaseSourcesAsync(Rfq rfq, CancellationToken cancellationToken)
    {
        var quantities = RfqRequisitionSourcing.QuantitiesOf(await lines.ListAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false));
        if (quantities.Count > 0)
        {
            await sourcing.ReleaseAsync(quantities, rfq.Id, cancellationToken).ConfigureAwait(false);
        }
        else if (rfq.PurchaseRequisitionId is { } requisitionId)
        {
            await sourcing.ReopenAsync(requisitionId, cancellationToken).ConfigureAwait(false);
        }
    }
}
