// <copyright file="ReceiveSubcontractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopControl.Subcontracting;

/// <summary>Consumes the components sent in proportion, accrues the service and confirms the operation.</summary>
/// <param name="store">The production orders.</param>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="subcontractLines">The subcontract components.</param>
/// <param name="orderLines">The components of the orders.</param>
/// <param name="operations">The operations of the orders.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="consumer">The component consumption.</param>
/// <param name="ledger">The production ledger.</param>
/// <param name="reader">The view builder.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ReceiveSubcontractCommandHandler(
    ProductionOrderStore store,
    IRepository<ManufacturingSubcontractOrder> subcontracts,
    IRepository<ManufacturingSubcontractLine> subcontractLines,
    IRepository<ProductionOrderLine> orderLines,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOperationConfirmation> confirmations,
    ProductionMaterialConsumer consumer,
    ProductionLedger ledger,
    SubcontractReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveSubcontractCommand, SubcontractOrderDto>
{
    /// <inheritdoc/>
    public Task<SubcontractOrderDto> Handle(ReceiveSubcontractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubcontractOrderDto> HandleCoreAsync(ReceiveSubcontractCommand request, CancellationToken cancellationToken)
    {
        var subcontract = await subcontracts.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw ShopControlErrors.SubcontractNotFound();
        var order = await store.RequireOpenAsync(subcontract.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        if (!subcontract.IsOpen)
        {
            throw ShopControlErrors.SubcontractStatus(subcontract.SubcontractNumber, subcontract.Status);
        }

        var date = request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var good = ProductionAmounts.Quantity(request.GoodQuantity.Value!.Value);
        var scrap = ProductionAmounts.Quantity(request.ScrapQuantity.Value ?? 0m);
        var held = subcontract.HeldQuantity;
        if (good + scrap <= 0m || good + scrap > held)
        {
            throw ShopControlErrors.SubcontractReceipt(held);
        }

        var isLast = good + scrap == held;
        await ConsumeAsync(order, subcontract, (good + scrap, isLast, date), cancellationToken).ConfigureAwait(false);
        var cost = ProductionAmounts.Money(subcontract.UnitCost * good);
        await ConfirmAsync(order, subcontract, (good, scrap, cost, date), cancellationToken).ConfigureAwait(false);

        subcontract.ReceivedQuantity += good;
        subcontract.ScrappedQuantity += scrap;
        subcontract.TotalCost += cost;
        subcontract.Status = isLast ? ManufacturingSubcontractStatuses.Received : ManufacturingSubcontractStatuses.PartiallyReceived;
        subcontract.ReceivedAt = clock.UtcNow;
        subcontracts.Update(subcontract);
        store.Touch(order);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(subcontract, cancellationToken).ConfigureAwait(false);
    }

    private async Task ConsumeAsync(ManufacturingProductionOrder order, ManufacturingSubcontractOrder subcontract, (decimal Processed, bool IsLast, DateOnly Date) receipt, CancellationToken cancellationToken)
    {
        var id = subcontract.Id;
        var rows = await subcontractLines.ListAsync(l => l.SubcontractOrderId == id, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows.OrderBy(l => l.Id))
        {
            var share = ProductionAmounts.Quantity(row.QuantitySent * receipt.Processed / subcontract.Quantity);
            var quantity = receipt.IsLast ? row.QuantityHeld : Math.Min(share, row.QuantityHeld);
            if (quantity <= 0m)
            {
                continue;
            }

            var line = await orderLines.GetByIdAsync(row.ProductionOrderLineId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.ForeignLine();
            _ = await consumer.ConsumeSubcontractedAsync(order, line, quantity, (subcontract.SubcontractWarehouseId, receipt.Date), cancellationToken).ConfigureAwait(false);
            row.QuantityConsumed += quantity;
            subcontractLines.Update(row);
        }
    }

    private async Task ConfirmAsync(ManufacturingProductionOrder order, ManufacturingSubcontractOrder subcontract, (decimal Good, decimal Scrap, decimal Cost, DateOnly Date) receipt, CancellationToken cancellationToken)
    {
        var operation = await operations.GetByIdAsync(subcontract.ProductionOrderOperationId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OperationNotFound();
        if (string.Equals(operation.Status, ProductionOrderOperation.Done, StringComparison.Ordinal))
        {
            throw ProductionOrderErrors.OperationCompleted(operation.Sequence);
        }

        var isFinal = operation.CompletedQuantity + operation.ScrappedQuantity + receipt.Good + receipt.Scrap >= order.TargetQuantity;
        var confirmation = new ProductionOperationConfirmation
        {
            ConfirmationNumber = ProductionAmounts.Number("CNF", clock.UtcNow),
            ProductionOrderId = order.Id,
            ProductionOrderOperationId = operation.Id,
            GoodQuantity = receipt.Good,
            ScrapQuantity = receipt.Scrap,
            IsFinal = isFinal,
            PostingDate = receipt.Date,
            ConfirmedBy = currentUser.UserId,
            ConfirmedAt = clock.UtcNow,
        };
        confirmation.JournalEntryId = await ledger.PostSubcontractServiceAsync(order, receipt.Cost, receipt.Date, confirmation.Id, cancellationToken).ConfigureAwait(false);
        await confirmations.AddAsync(confirmation, cancellationToken).ConfigureAwait(false);

        operation.CompletedQuantity += receipt.Good;
        operation.ScrappedQuantity += receipt.Scrap;
        operation.Status = isFinal ? ProductionOrderOperation.Done : ProductionOrderOperation.Running;
        operation.StartedAt ??= confirmation.ConfirmedAt;
        operation.CompletedAt = isFinal ? confirmation.ConfirmedAt : null;
        operations.Update(operation);
        order.ScrappedQuantity += receipt.Scrap;
        order.ActualSubcontractCost += receipt.Cost;
    }
}
