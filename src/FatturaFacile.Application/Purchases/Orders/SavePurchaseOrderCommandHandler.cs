// <copyright file="SavePurchaseOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// Handles <see cref="SavePurchaseOrderCommand"/> (Laravel "SavePurchaseOrder" create and update): the number comes from
/// the gapless "purchase_order" series of the document year, the lines and totals are computed in decimal arithmetic, and
/// only a draft or sent order can be updated. The supplier eligibility and approval workflows of the procurement module are
/// not ported.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SavePurchaseOrderCommandHandler(
    IRepository<PurchaseOrder> orders,
    PurchaseOrderLineStore lines,
    IDocumentSequence sequence,
    IDocumentEventRecorder events,
    PurchaseOrderAssembler assembler,
    IPurchaseBudgetControl budgetControl,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SavePurchaseOrderCommand, PurchaseOrderDto>
{
    /// <inheritdoc/>
    public Task<PurchaseOrderDto> Handle(SavePurchaseOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void ApplyHeader(PurchaseOrder order, SavePurchaseOrderCommand command)
    {
        if (command.SupplierId.HasValue)
        {
            order.ChangeSupplier(command.SupplierId.Value!.Value);
        }

        if (command.Date.HasValue)
        {
            order.ChangeDate(command.Date.Value!.Value);
        }

        if (command.Currency.HasValue)
        {
            order.ChangeCurrency(command.Currency.Value!);
        }

        if (command.DeliveryDueDate.HasValue)
        {
            order.SetDeliveryDueDate(command.DeliveryDueDate.Value);
        }

        if (command.Notes.HasValue)
        {
            order.SetNotes(command.Notes.Value);
        }
    }

    private async Task<PurchaseOrderDto> HandleCoreAsync(SavePurchaseOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseOrder order;
        if (command.Id is { } id)
        {
            order = await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PurchaseOrder), id);
            await UpdateAsync(order, command, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            order = await CreateAsync(command, cancellationToken).ConfigureAwait(false);
            await budgetControl.CheckAsync(order, BudgetSpendStages.Create, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private async Task<PurchaseOrder> CreateAsync(SavePurchaseOrderCommand command, CancellationToken cancellationToken)
    {
        var date = command.Date.Value!.Value;
        var number = await sequence.NextAsync(DocumentTypes.PurchaseOrder, date.Year, cancellationToken).ConfigureAwait(false);
        var order = new PurchaseOrder(command.SupplierId.Value!.Value, number.Number, date, command.Currency.Value!);
        ApplyHeader(order, command);
        _ = await lines.WriteAsync(order, command.Items.Value!, replace: false, cancellationToken).ConfigureAwait(false);
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.PurchaseOrder, order.Id, "created", payload: null, cancellationToken).ConfigureAwait(false);
        return order;
    }

    private async Task UpdateAsync(PurchaseOrder order, SavePurchaseOrderCommand command, CancellationToken cancellationToken)
    {
        PurchaseOrderRules.AssertEditable(order);
        if (command.Items.Value is { } items)
        {
            _ = await lines.WriteAsync(order, items, replace: true, cancellationToken).ConfigureAwait(false);
        }

        ApplyHeader(order, command);
        await events.RecordAsync(DocumentTypes.PurchaseOrder, order.Id, "updated", payload: null, cancellationToken).ConfigureAwait(false);
    }
}
