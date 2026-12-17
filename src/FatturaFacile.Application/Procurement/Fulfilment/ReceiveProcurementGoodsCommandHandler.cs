// <copyright file="ReceiveProcurementGoodsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.GoodsReceiving.Posting;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Receives goods against an order (Laravel "PurchaseReceiptController::store"): the policy refuses the creator of the order and the statuses that cannot receive.
/// </summary>
/// <param name="access">The order access.</param>
/// <param name="processor">The processor of the goods receipts.</param>
/// <param name="ledger">The accrual entry of the receipt.</param>
/// <param name="stock">The stock bookings of the receipt.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="orderLines">The order lines.</param>
/// <param name="inspections">The inbound inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveProcurementGoodsCommandHandler(
    PurchaseOrderAccess access,
    PurchaseReceiptProcessor processor,
    IGoodsReceiptJournalPoster ledger,
    ProcurementStockBooker stock,
    ICurrentUserService currentUser,
    IRepository<PurchaseOrderLine> orderLines,
    InboundInspections inspections,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReceiveProcurementGoodsCommand, PurchaseReceiptDto>
{
    /// <inheritdoc/>
    public Task<PurchaseReceiptDto> Handle(ReceiveProcurementGoodsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PurchaseReceiptDto> HandleCoreAsync(ReceiveProcurementGoodsCommand request, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new UnauthenticatedException();
        var order = await access.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        PurchaseOrderFulfilmentGuard.RequireReceivable(order, user);
        var (receipt, lines) = await processor.ProcessAsync(order, request.Input, user, cancellationToken).ConfigureAwait(false);
        _ = await ledger.PostAsync(receipt, lines, cancellationToken).ConfigureAwait(false);
        await stock.ReceiveAsync(order, receipt, lines, request.Input, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        var ordered = (await orderLines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id);
        await inspections.OpenAsync(order, receipt, [.. lines.Select(l => (ordered[l.PurchaseOrderLineId], l.QuantityAccepted, l.LotNumber))], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return FulfilmentPresenter.MapReceipt(receipt, lines);
    }
}
