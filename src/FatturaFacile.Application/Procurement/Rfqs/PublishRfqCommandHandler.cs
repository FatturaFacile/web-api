// <copyright file="PublishRfqCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="PublishRfqCommand"/> (Laravel "PublishAndDispatchRfqHandler").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="lines">The RFQ line repository.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="suppliers">The supplier repository.</param>
/// <param name="eligibility">The supplier eligibility rule.</param>
/// <param name="noticeFactory">The notice factory.</param>
/// <param name="noticeSender">The notice sender.</param>
public sealed class PublishRfqCommandHandler(
    RfqWorkspace workspace,
    IRepository<RfqLine> lines,
    IRepository<RfqInvitation> invitations,
    IRepository<Supplier> suppliers,
    SupplierOrderEligibility eligibility,
    RfqNoticeFactory noticeFactory,
    RfqNoticeSender noticeSender)
    : IRequestHandler<PublishRfqCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(PublishRfqCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(PublishRfqCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!RfqStatuses.CanBePublished(rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} cannot be published.");
        }

        var rows = await invitations.ListAsync(i => i.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false);
        await EnsureReadyAsync(rfq, rows.Count, cancellationToken).ConfigureAwait(false);
        var deadline = rfq.EffectiveDeadline();
        var notices = new List<RfqNotice>();
        foreach (var invitation in rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id))
        {
            var supplier = await suppliers.GetByIdAsync(invitation.SupplierId, cancellationToken).ConfigureAwait(false)
                ?? throw ProcurementErrors.RuleViolation("supplier_ids", "Invited supplier record is missing.");
            await eligibility.RequireAsync(supplier, cancellationToken).ConfigureAwait(false);
            var token = RfqTokens.NewToken();
            invitation.Send(RfqTokens.Hash(token), deadline, workspace.UtcNow);
            invitations.Update(invitation);
            if (await noticeFactory.BuildAsync(rfq, invitation, RfqNoticeKind.Invitation, new RfqNoticeExtras { Token = token, Deadline = deadline }, cancellationToken).ConfigureAwait(false) is { } notice)
            {
                notices.Add(notice);
            }
        }

        rfq.Publish(workspace.Today, deadline);
        workspace.Update(rfq);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["status"] = RfqStatuses.BiddingOpen,
            ["invited_suppliers"] = rows.Count,
            ["submission_deadline"] = deadline,
        };
        await workspace.RecordAsync(rfq, "published", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        await noticeSender.SendAsync(notices, cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Standard, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureReadyAsync(Rfq rfq, int invitationCount, CancellationToken cancellationToken)
    {
        if (!await lines.AnyAsync(l => l.RfqId == rfq.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("lines", "At least one line item is required before publishing an RFQ.");
        }

        if (invitationCount == 0)
        {
            throw ProcurementErrors.RuleViolation("supplier_ids", "At least one qualified supplier must be invited before publishing an RFQ.");
        }

        if (rfq.EffectiveDeadline() <= workspace.UtcNow)
        {
            throw ProcurementErrors.RuleViolation("submission_deadline", "The submission deadline must be in the future.");
        }
    }
}
