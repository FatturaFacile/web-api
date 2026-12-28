// <copyright file="DecideProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Approves or rejects a purchase order that waits for approval (Laravel "ProcurementApprovalService::decideManually"):
/// four-eyes, so the creator of the order cannot approve it. No workflow instance ever runs, so every pending order is
/// decided here.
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
            await budgetControl.CheckAsync(order, BudgetSpendStages.Approve, cancellationToken).ConfigureAwait(false);
            order.Approve(clock.UtcNow, user);
        }
        else
        {
            PurchaseOrderGuard.RequireRejectable(order);
            order.Reject();
        }

        await journal.RecordAsync(order.Id, request.Approve ? "approved" : "rejected", payload: null, cancellationToken).ConfigureAwait(false);
        if (request.Approve)
        {
            await encumbrance.CommitAsync(order, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        if (request.Approve)
        {
            await academy.PublishAsync(
                AcademyErpEvents.PurchaseOrderApproved,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["purchase_order_id"] = order.Id },
                cancellationToken).ConfigureAwait(false);
        }

        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
