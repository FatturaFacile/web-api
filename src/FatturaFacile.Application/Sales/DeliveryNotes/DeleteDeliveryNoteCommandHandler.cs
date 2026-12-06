// <copyright file="DeleteDeliveryNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeliveryNotes;

/// <summary>
/// Handles <see cref="DeleteDeliveryNoteCommand"/> (Laravel "DeliveryFulfillmentService::deleteDraft"): the draft note
/// and its lines are soft deleted and the quantities go back to the lines of its order, which is open again for them.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="noteLines">The delivery note line store.</param>
/// <param name="items">The delivery note line repository.</param>
/// <param name="orders">The order repository.</param>
/// <param name="orderLines">The order line store.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteDeliveryNoteCommandHandler(
    IRepository<DeliveryNote> notes,
    DeliveryNoteLineStore noteLines,
    IRepository<DeliveryNoteItem> items,
    IRepository<SalesOrder> orders,
    SalesOrderLineStore orderLines,
    IRepository<SalesOrderItem> orderItems,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDeliveryNoteCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteDeliveryNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var note = await notes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DeliveryNote), id);
        DeliveryNoteLifecycleRules.AssertDeletable(note);
        var lines = await noteLines.ListAsync(id, cancellationToken).ConfigureAwait(false);
        if (note.SalesOrderId is { } orderId)
        {
            await GiveBackAsync(orderId, lines, cancellationToken).ConfigureAwait(false);
        }

        foreach (var line in lines)
        {
            items.Remove(line);
        }

        notes.Remove(note);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }

    private async Task GiveBackAsync(Guid orderId, IReadOnlyList<DeliveryNoteItem> lines, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false);
        if (order is null)
        {
            return;
        }

        DeliveryNoteLifecycleRules.AssertOrderOpen(order);
        var orderRows = await orderLines.ListAsync(orderId, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines.Where(l => l.SalesOrderItemId is not null))
        {
            var orderRow = orderRows.FirstOrDefault(r => r.Id == line.SalesOrderItemId);
            if (orderRow is null)
            {
                continue;
            }

            var delivered = Math.Max(0m, Math.Round(orderRow.QuantityDelivered - line.Quantity, 4, MidpointRounding.AwayFromZero));
            orderRow.SetFulfillment(delivered, orderRow.QuantityReserved, orderRow.QuantityInvoiced);
            orderItems.Update(orderRow);
        }

        order.RecordDeliveryReverted(orderRows);
    }
}
