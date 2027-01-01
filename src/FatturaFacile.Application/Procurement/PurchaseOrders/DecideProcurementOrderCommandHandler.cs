// <copyright file="DecideProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Approves or rejects a purchase order that waits for approval. While its approval workflow runs, the decision is the vote
/// of the caller on the pending step, so the levels of the matrix hold; the creator and the submitter cannot approve, and
/// rejecting as one of them withdraws the approval. An order without a running workflow is decided by hand (Laravel
/// "ProcurementApprovalService::decideManually"): four-eyes, so the creator of the order cannot approve it.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="encumbrance">The commitment of the order in the management ledger.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="voter">The running approval of the order.</param>
/// <param name="closer">Closes a withdrawn approval.</param>
/// <param name="outcomes">What follows a closed approval.</param>
/// <param name="compliance">The supplier compliance gate.</param>
public sealed class DecideProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    PurchaseOrderLoader loader,
    IUnitOfWork unitOfWork,
    PurchaseOrderEncumbrancePoster encumbrance,
    IAcademyErpEventPublisher academy,
    IPurchaseBudgetControl budgetControl,
    WorkflowSubjectVoter voter,
    WorkflowInstanceCloser closer,
    WorkflowOutcomeDispatcher outcomes,
    SupplierPurchaseGate compliance)
    : IRequestHandler<DecideProcurementOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(DecideProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(DecideProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new UnauthenticatedException();
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.Approve)
        {
            PurchaseOrderGuard.RequireApprovable(order, user);
            await compliance.EnsureAsync(order.SupplierId, SupplierMasterRules.ApproveStage, order.Id, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            PurchaseOrderGuard.RequireRejectable(order);
        }

        var running = await voter.RunningAsync(ProcurementWorkflows.OrderSubject, order.Id, cancellationToken).ConfigureAwait(false);
        if (running is null || order.WorkflowInstanceId != running.Id)
        {
            await DecideByHandAsync(order, request.Approve, user, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            await DecideInWorkflowAsync(order, running, request, user, cancellationToken).ConfigureAwait(false);
        }

        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private async Task DecideInWorkflowAsync(
        PurchaseOrder order,
        WorkflowInstance running,
        DecideProcurementOrderCommand request,
        Guid user,
        CancellationToken cancellationToken)
    {
        var comment = request.Input.Reason.Value ?? request.Input.Notes.Value;
        if (request.Approve || (user != running.InitiatorUserId && user != order.CreatedBy))
        {
            await voter.VoteAsync(running, user, request.Approve, comment, cancellationToken).ConfigureAwait(false);
            return;
        }

        _ = await closer.CloseAsync(running, WorkflowAuditEvents.Withdrawn, ProcurementWorkflows.RejectedByRequester, cancellationToken).ConfigureAwait(false);
        running.WithdrawnAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await outcomes.CompleteAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task DecideByHandAsync(PurchaseOrder order, bool approve, Guid user, CancellationToken cancellationToken)
    {
        if (approve)
        {
            await budgetControl.CheckAsync(order, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            order.Approve(clock.UtcNow, user);
        }
        else
        {
            order.Reject();
        }

        await journal.RecordAsync(order.Id, approve ? "approved" : "rejected", payload: null, cancellationToken).ConfigureAwait(false);
        if (approve)
        {
            await encumbrance.CommitAsync(order, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        if (approve)
        {
            await academy.PublishAsync(
                AcademyErpEvents.PurchaseOrderApproved,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["purchase_order_id"] = order.Id },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
