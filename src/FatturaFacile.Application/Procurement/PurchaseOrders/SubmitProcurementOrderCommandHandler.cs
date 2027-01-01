// <copyright file="SubmitProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Submits a draft purchase order for approval (Laravel "ProcurementApprovalService::submit"): an order without lines is
/// refused; when an approval matrix applies the order is locked, waits in "pending_approval" and its approval workflow runs
/// the levels of the matrix, else it is approved at once by the submitter.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="planner">The approval planner.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="encumbrance">The commitment of the order in the management ledger.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="approvals">Starts the approval workflow.</param>
/// <param name="outcomes">What follows an approval that ends at once.</param>
public sealed class SubmitProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderLine> lines,
    PurchaseOrderApprovalPlanner planner,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    PurchaseOrderLoader loader,
    IUnitOfWork unitOfWork,
    PurchaseOrderEncumbrancePoster encumbrance,
    IPurchaseBudgetControl budgetControl,
    ProcurementApprovalStarter approvals,
    WorkflowOutcomeDispatcher outcomes)
    : IRequestHandler<SubmitProcurementOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(SubmitProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(SubmitProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderGuard.RequireSubmittable(order);
        if (order.TotalAmount <= 0m && !await lines.AnyAsync(l => l.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("lines", "A purchase order without lines cannot be submitted.");
        }

        await budgetControl.CheckAsync(order, BudgetSpendStages.Submit, cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        var levels = await planner.PlanAsync(order, cancellationToken).ConfigureAwait(false);
        order.MarkSubmitted(now);
        if (levels.Count > 0)
        {
            var submitter = currentUser.UserId ?? throw new UnauthenticatedException();
            var definition = await approvals.PrepareAsync(levels, submitter, order, cancellationToken).ConfigureAwait(false);
            order.AwaitApproval();
            await journal.RecordAsync(order.Id, "submitted", payload: null, cancellationToken).ConfigureAwait(false);
            await approvals.StartAsync(definition, order, submitter, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await budgetControl.CheckAsync(order, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            order.Approve(now, currentUser.UserId);
            await journal.RecordAsync(order.Id, "approved", payload: null, cancellationToken).ConfigureAwait(false);
            await encumbrance.CommitAsync(order, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        await outcomes.CompleteAsync(cancellationToken).ConfigureAwait(false);
        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
