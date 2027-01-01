// <copyright file="SubmitRequisitionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Handles <see cref="SubmitRequisitionCommand"/> (Laravel "SubmitPurchaseRequisitionHandler"): checks the budget (a hard
/// block stops the submission), resolves the approval chain (approval matrices, else the default tiers) and either approves the requisition at once (no tier) or locks it
/// pending the first tier. The approvers of the first level get
/// their one-click links (not on the legacy routes, as in Laravel).
/// </summary>
/// <param name="requisitions">The requisition repository.</param>
/// <param name="lineWriter">The line writer.</param>
/// <param name="budget">The budget gateway.</param>
/// <param name="planner">The approval chain planner.</param>
/// <param name="logs">The history writer.</param>
/// <param name="access">The authorization rules.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="clock">The clock.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="notifier">Sends the approvers their links.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one handler, injected.")]
public sealed class SubmitRequisitionCommandHandler(
    IRepository<PurchaseRequisition> requisitions,
    RequisitionLineWriter lineWriter,
    IRequisitionBudgetGateway budget,
    RequisitionApprovalPlanner planner,
    RequisitionLogWriter logs,
    RequisitionAccess access,
    RequisitionAssembler assembler,
    IDateTimeProvider clock,
    IPurchaseBudgetControl budgetControl,
    RequisitionApprovalNotifier notifier,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitRequisitionCommand, SubmitRequisitionResult>
{
    /// <summary>
    /// The code of the refusal to submit a requisition in a wrong status.
    /// </summary>
    public const string NotSubmittableCode = "requisition_not_submittable";

    /// <inheritdoc/>
    public Task<SubmitRequisitionResult> Handle(SubmitRequisitionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubmitRequisitionResult> HandleCoreAsync(SubmitRequisitionCommand command, CancellationToken cancellationToken)
    {
        var requisition = await requisitions.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseRequisition), command.Id);
        await access.EnsureCanChangeAsync(requisition, command.Legacy, cancellationToken).ConfigureAwait(false);
        if (!RequisitionStatuses.IsSubmittable(requisition.Status, command.Legacy) || (command.Legacy && requisition.IsLocked))
        {
            throw new BusinessRuleViolationException(NotSubmittableCode, $"A requisition in status {requisition.Status} cannot be submitted.");
        }

        var lines = await lineWriter.ListAsync(requisition.Id, cancellationToken).ConfigureAwait(false);
        if (lines.Count == 0)
        {
            throw new ValidationException([new ValidationFailure("lines", "The lines field is required.")]);
        }

        await budgetControl.CheckAsync(requisition, BudgetSpendStages.Submit, cancellationToken).ConfigureAwait(false);

        var channel = command.Channel ?? "web";
        var actor = access.RequireUserId();
        var now = clock.UtcNow;
        var amounts = new Dictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var key = (line.CostCenterId ?? requisition.CostCenterId)?.ToString() ?? "__UNASSIGNED__";
            amounts[key] = amounts.GetValueOrDefault(key) + line.EstimatedLineTotal;
        }

        var year = requisition.RequestedDeliveryDate?.Year ?? now.Year;
        var check = await budget.CheckAsync(amounts, requisition.Currency, year, requisition.Id, cancellationToken).ConfigureAwait(false);
        requisition.RecordBudgetCheck(check.ToSnapshot());
        await logs.AppendAsync(requisition, new RequisitionLogEntry(0, actor, RequisitionApprovalLog.BudgetChecked, channel, check.IsOverBudget ? "Budget exceeded." : null, command.IpAddress, command.UserAgent, check.ToSnapshot()), cancellationToken).ConfigureAwait(false);
        if (check.Blocks)
        {
            requisition.BlockForBudget();
            requisitions.Update(requisition);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new SubmitRequisitionResult(await assembler.AssembleAsync(requisition, withSteps: false, cancellationToken).ConfigureAwait(false), BudgetBlocked: true);
        }

        if (check.IsOverBudget || command.AcknowledgeBudgetWarning)
        {
            requisition.AcknowledgeBudgetWarning();
        }

        await logs.AppendAsync(requisition, new RequisitionLogEntry(0, actor, RequisitionApprovalLog.Submitted, channel, IpAddress: command.IpAddress, UserAgent: command.UserAgent), cancellationToken).ConfigureAwait(false);
        var tiers = await planner.PlanAsync(requisition, cancellationToken).ConfigureAwait(false);
        if (tiers.Count == 0)
        {
            await budgetControl.CheckAsync(requisition, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            requisition.AutoApprove(now);
            await logs.AppendAsync(requisition, new RequisitionLogEntry(0, actor, RequisitionApprovalLog.Approved, channel, "Auto-approved (no matching workflow tier required).", command.IpAddress, command.UserAgent), cancellationToken).ConfigureAwait(false);
        }
        else
        {
            requisition.StartApproval(RequisitionApprovalChain.Serialize(tiers), tiers[0].Level, now);
        }

        requisitions.Update(requisition);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(requisition, cancellationToken).ConfigureAwait(false);
        if (tiers.Count > 0 && !command.Legacy)
        {
            await notifier.NotifyAsync(requisition, tiers[0], [actor], cancellationToken).ConfigureAwait(false);
        }

        return new SubmitRequisitionResult(await assembler.AssembleAsync(requisition, withSteps: false, cancellationToken).ConfigureAwait(false), BudgetBlocked: false);
    }
}
