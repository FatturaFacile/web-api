// <copyright file="ReopenProcurementOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Reopens a closed order (Laravel "PurchaseOrderLifecycleService::reopen"): partially received when goods were already received, approved otherwise.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="loader">The loader of the related rows.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReopenProcurementOrderCommandHandler(
    PurchaseOrderAccess access,
    IRepository<PurchaseOrderLine> lines,
    PurchaseOrderJournal journal,
    PurchaseOrderLoader loader,
    IPurchaseBudgetControl budgetControl,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReopenProcurementOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(ReopenProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(ReopenProcurementOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireReopenable(order);
        var received = await lines.AnyAsync(l => l.PurchaseOrderId == order.Id && l.QuantityReceived > 0m, cancellationToken).ConfigureAwait(false);
        order.Reopen(received);
        await journal.RecordAsync(order.Id, "reopened", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        return await loader.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
