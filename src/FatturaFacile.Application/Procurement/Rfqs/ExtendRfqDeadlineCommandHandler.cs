// <copyright file="ExtendRfqDeadlineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Handles <see cref="ExtendRfqDeadlineCommand"/> (Laravel "ExtendRfqDeadlineHandler").
/// </summary>
/// <param name="workspace">The RFQ workspace.</param>
/// <param name="invitations">The invitation repository.</param>
/// <param name="noticeFactory">The notice factory.</param>
/// <param name="noticeSender">The notice sender.</param>
public sealed class ExtendRfqDeadlineCommandHandler(
    RfqWorkspace workspace,
    IRepository<RfqInvitation> invitations,
    RfqNoticeFactory noticeFactory,
    RfqNoticeSender noticeSender)
    : IRequestHandler<ExtendRfqDeadlineCommand, RfqDto>
{
    /// <inheritdoc/>
    public Task<RfqDto> Handle(ExtendRfqDeadlineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RfqDto> HandleCoreAsync(ExtendRfqDeadlineCommand request, CancellationToken cancellationToken)
    {
        var rfq = await workspace.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!RfqStatuses.CanExtendDeadline(rfq.Status))
        {
            throw ProcurementErrors.RuleViolation("status", $"An RFQ in status {rfq.Status} cannot extend its deadline.");
        }

        var deadline = RfqDeadline.Normalize(request.SubmissionDeadline ?? DateTime.UnixEpoch);
        if (deadline <= workspace.UtcNow)
        {
            throw ProcurementErrors.RuleViolation("submission_deadline", "The new submission deadline must be in the future.");
        }

        var previous = rfq.EffectiveDeadline();
        if (deadline <= previous)
        {
            throw ProcurementErrors.RuleViolation("submission_deadline", "The new submission deadline must be later than the current deadline.");
        }

        var wasOpen = !StatusMatch.Is(rfq.Status, RfqStatuses.Draft);
        rfq.ExtendDeadline(deadline);
        workspace.Update(rfq);
        var rows = await invitations.ListAsync(i => i.RfqId == rfq.Id && i.Status != InvitationStatuses.Declined, cancellationToken).ConfigureAwait(false);
        var notices = new List<RfqNotice>();
        foreach (var invitation in rows.OrderBy(i => i.CreatedAt).ThenBy(i => i.Id))
        {
            invitation.SetTokenExpiry(deadline);
            invitations.Update(invitation);
            if (wasOpen && await noticeFactory.BuildAsync(rfq, invitation, RfqNoticeKind.DeadlineExtended, new RfqNoticeExtras { Deadline = deadline }, cancellationToken).ConfigureAwait(false) is { } notice)
            {
                notices.Add(notice);
            }
        }

        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["previous_deadline"] = previous, ["submission_deadline"] = deadline };
        await workspace.RecordAsync(rfq, "deadline_extended", payload, cancellationToken).ConfigureAwait(false);
        await workspace.SaveAsync(cancellationToken).ConfigureAwait(false);
        await noticeSender.SendAsync(notices, cancellationToken).ConfigureAwait(false);
        return await workspace.PresentAsync(rfq, RfqInclude.Standard, cancellationToken).ConfigureAwait(false);
    }
}
