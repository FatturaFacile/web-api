// <copyright file="PurchaseOrderWorkflowOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Procurement.Approvals;

/// <summary>
/// Applies the end of an approval workflow to its purchase order (Laravel "ProcurementApprovalService::applyOutcome"):
/// approved, rejected, or back to draft when the approval was cancelled or ran out of time.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="encumbrance">The commitment of the order in the management ledger.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
/// <param name="compliance">The supplier compliance gate.</param>
public sealed class PurchaseOrderWorkflowOutcome(
    IRepository<PurchaseOrder> orders,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    PurchaseOrderEncumbrancePoster encumbrance,
    IPurchaseBudgetControl budgetControl,
    IAcademyErpEventPublisher academy,
    SupplierPurchaseGate compliance) : IWorkflowOutcomeHandler
{
    /// <inheritdoc/>
    public string SubjectType => ProcurementWorkflows.OrderSubject;

    /// <inheritdoc/>
    public Task<bool> ApplyAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return ApplyCoreAsync(instance, actorId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task CompletedAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return CompletedCoreAsync(instance, cancellationToken);
    }

    private async Task<bool> ApplyCoreAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
        if (order is null
            || order.WorkflowInstanceId != instance.Id
            || !string.Equals(order.Status, PurchaseOrderStatus.PendingApproval, StringComparison.Ordinal))
        {
            return false;
        }

        if (string.Equals(instance.Status, WorkflowInstanceStatuses.Approved, StringComparison.Ordinal))
        {
            await compliance.EnsureAsync(order.SupplierId, SupplierMasterRules.ApproveStage, order.Id, cancellationToken).ConfigureAwait(false);
            await budgetControl.CheckAsync(order, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            order.Approve(clock.UtcNow, actorId);
            await journal.RecordAsync(order.Id, "approved", payload: null, cancellationToken).ConfigureAwait(false);
            await encumbrance.CommitAsync(order, cancellationToken).ConfigureAwait(false);
        }
        else if (string.Equals(instance.Status, WorkflowInstanceStatuses.Rejected, StringComparison.Ordinal)
            || string.Equals(instance.ClosingReason, ProcurementWorkflows.RejectedByRequester, StringComparison.Ordinal))
        {
            order.Reject();
            await journal.RecordAsync(order.Id, "rejected", payload: null, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            order.ReturnToDraft();
        }

        orders.Update(order);
        return true;
    }

    private async Task CompletedCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
        if (order is null)
        {
            return;
        }

        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        if (string.Equals(order.Status, PurchaseOrderStatus.Approved, StringComparison.Ordinal))
        {
            await academy.PublishAsync(
                AcademyErpEvents.PurchaseOrderApproved,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["purchase_order_id"] = order.Id },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
