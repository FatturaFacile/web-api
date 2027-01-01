// <copyright file="CancelProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Cancels a purchase order before any receipt (Laravel "ProcurementService::cancelPurchaseOrder"): the agreement gets back
/// what the lines consumed, the order is unlocked and its budget commitment released.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="consumption">The release of the agreement consumption.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="encumbrance">The commitment of the order in the management ledger.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="voter">The running approval of the order.</param>
/// <param name="closer">Closes the approval of a cancelled order.</param>
public sealed class CancelProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderLine> lines,
    PurchaseOrderContractConsumption consumption,
    PurchaseOrderJournal journal,
    PurchaseOrderLoader loader,
    IUnitOfWork unitOfWork,
    PurchaseOrderEncumbrancePoster encumbrance,
    IPurchaseBudgetControl budgetControl,
    WorkflowSubjectVoter voter,
    WorkflowInstanceCloser closer)
    : IRequestHandler<CancelProcurementOrderCommand, PurchaseOrderDto>
{
    /// <summary>
    /// The reason recorded when the request names none.
    /// </summary>
    public const string DefaultReason = "Cancelled by authorized user";

    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(CancelProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(CancelProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderGuard.RequireCancellable(order);
        if (await lines.AnyAsync(l => l.PurchaseOrderId == order.Id && l.QuantityReceived > 0m, cancellationToken).ConfigureAwait(false))
        {
            throw ProcurementErrors.RuleViolation("status", $"An order in status {order.Status} cannot be cancelled.");
        }

        await consumption.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
        order.Cancel();
        var reason = ProcurementInputs.Text(request.Reason) ?? DefaultReason;
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["reason"] = reason };
        await journal.RecordAsync(order.Id, "cancelled", payload, cancellationToken).ConfigureAwait(false);
        await encumbrance.ReleaseAsync(order, reason, cancellationToken).ConfigureAwait(false);
        var running = await voter.RunningAsync(ProcurementWorkflows.OrderSubject, order.Id, cancellationToken).ConfigureAwait(false);
        if (running is not null)
        {
            _ = await closer.CloseAsync(running, WorkflowAuditEvents.Cancelled, reason, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
