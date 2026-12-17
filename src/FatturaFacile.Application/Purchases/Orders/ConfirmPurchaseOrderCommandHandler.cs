// <copyright file="ConfirmPurchaseOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Handles <see cref="ConfirmPurchaseOrderCommand"/> (Laravel "SavePurchaseOrder::confirm"): a draft or approved order moves
/// to sent. The approval matrix, the supplier compliance gate and the supplier eligibility guard of the procurement module
/// are not ported, so an order is never held back for approval.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmPurchaseOrderCommandHandler(
    IRepository<PurchaseOrder> orders,
    IDocumentEventRecorder events,
    PurchaseOrderAssembler assembler,
    IPurchaseBudgetControl budgetControl,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmPurchaseOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(ConfirmPurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseOrder), id);
        PurchaseOrderRules.AssertConfirmable(order);
        order.Send();
        await events.RecordAsync(DocumentTypes.PurchaseOrder, order.Id, "confirmed", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
