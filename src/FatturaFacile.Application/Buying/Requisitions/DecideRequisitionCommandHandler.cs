// <copyright file="DecideRequisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="DecideRequisitionCommand"/> (Laravel "ProcessRequisitionApprovalHandler"): the requester, the creator and
/// whoever already approved an earlier tier cannot approve or reject (four-eyes rule); the caller needs the role (or is the
/// user) of the current tier. An
/// approval advances to the next tier (whose approvers get their one-click links) or approves the requisition, a rejection
/// rejects it.
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="logRows">The history repository.</param>
/// <param name="logs">The history writer.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="notifier">Sends the approvers of the next level their links.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideRequisitionCommandHandler(
    IRepository<PurchaseRequisition> requisitions,
    IRepository<RequisitionApprovalLog> logRows,
    RequisitionLogWriter logs,
    RequisitionAccess access,
    RequisitionAssembler assembler,
    IDateTimeProvider clock,
    IPurchaseBudgetControl budgetControl,
    RequisitionApprovalNotifier notifier,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideRequisitionCommand, RequisitionDto>
{
    /// <summary>
    /// The code of the refusal to decide a requisition that is not waiting for approval.
    /// </summary>
    public const string NotPendingCode = "requisition_not_pending_approval";

    /// <inheritdoc/>
    public Task<RequisitionDto> Handle(DecideRequisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RequisitionDto> HandleCoreAsync(DecideRequisitionCommand command, CancellationToken cancellationToken)
    {
        var requisition = await requisitions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseRequisition), command.Id);
        if (!StatusMatch.Is(requisition.Status, RequisitionStatuses.PendingApproval))
        {
            throw new BusinessRuleViolationException(NotPendingCode, $"A requisition in status {requisition.Status} is not waiting for approval.");
        }

        var actor = access.RequireUserId();
        var chain = RequisitionApprovalChain.Read(requisition.ApprovalChain);
        var tier = chain.FirstOrDefault(t => t.Level == requisition.CurrentApprovalLevel) ?? throw new BusinessRuleViolationException(NotPendingCode, "The requisition has no pending approval step.");
        var history = await logRows.ListAsync(l => l.PurchaseRequisitionId == requisition.Id, cancellationToken).ConfigureAwait(false);
        var isMaker = access.IsOwnerOf(requisition);
        var alreadyApproved = history.Any(l => StatusMatch.Is(l.Action, RequisitionApprovalLog.Approved) && l.ApproverUserId == actor);
        if (isMaker || alreadyApproved || !RequisitionApprovalChain.AllowsActor(actor, await access.RoleAsync(cancellationToken).ConfigureAwait(false), tier))
        {
            throw new ForbiddenAccessException();
        }

        var now = clock.UtcNow;
        var channel = command.OneClickChannel ?? command.Channel ?? "web";
        var action = command.Approve ? RequisitionApprovalLog.Approved : RequisitionApprovalLog.Rejected;
        await logs.AppendAsync(requisition, new RequisitionLogEntry(tier.Level, actor, action, channel, command.Comment, command.IpAddress, command.UserAgent), cancellationToken).ConfigureAwait(false);
        var next = command.Approve ? chain.FirstOrDefault(t => t.Level > tier.Level) : null;
        if (!command.Approve)
        {
            requisition.Reject(now, command.Comment);
        }
        else if (next is not null)
        {
            requisition.AdvanceTo(next.Level);
        }
        else
        {
            await budgetControl.CheckAsync(requisition, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            requisition.Approve(now);
        }

        requisitions.Update(requisition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(requisition, cancellationToken).ConfigureAwait(false);
        if (next is not null && !command.Legacy)
        {
            var approvers = history.Where(l => StatusMatch.Is(l.Action, RequisitionApprovalLog.Approved) || StatusMatch.Is(l.Action, RequisitionApprovalLog.Submitted));
            await notifier.NotifyAsync(requisition, next, [actor, .. approvers.Select(l => l.ApproverUserId).OfType<Guid>()], cancellationToken).ConfigureAwait(false);
        }

        return await assembler.AssembleAsync(requisition, withSteps: false, cancellationToken).ConfigureAwait(false);
    }
}
