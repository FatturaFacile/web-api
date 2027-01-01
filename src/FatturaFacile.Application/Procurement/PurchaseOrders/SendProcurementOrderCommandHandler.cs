// <copyright file="SendProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Marks a purchase order as sent to the supplier (Laravel "PurchaseOrderLifecycleService::markSent"): the state machine must
/// allow the move from the current status.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="clock">The clock.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="compliance">The supplier compliance gate.</param>
public sealed class SendProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    IDateTimeProvider clock,
    PurchaseOrderJournal journal,
    PurchaseOrderLoader loader,
    IUnitOfWork unitOfWork,
    SupplierPurchaseGate compliance)
    : IRequestHandler<SendProcurementOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(SendProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(SendProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderGuard.RequireTransition(order, PurchaseOrderStatus.Sent);
        await compliance.EnsureAsync(order.SupplierId, SupplierMasterRules.IssueStage, order.Id, cancellationToken).ConfigureAwait(false);
        order.MarkSent(clock.UtcNow);
        await journal.RecordAsync(order.Id, "sent", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
