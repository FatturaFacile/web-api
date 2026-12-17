// <copyright file="CancelProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Application.ShopControl;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="CancelProductionOrderCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="movements">The material movements.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelProductionOrderCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<ProductionOperationConfirmation> confirmations,
    ProductionReservations reservations,
    IRepository<ManufacturingSubcontractOrder> subcontracts,
    ProductionOrderReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(CancelProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(CancelProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = order.Id;
        if (await movements.AnyAsync(m => m.ProductionOrderId == id, cancellationToken).ConfigureAwait(false)
            || await confirmations.AnyAsync(c => c.ProductionOrderId == id, cancellationToken).ConfigureAwait(false))
        {
            throw ProductionOrderErrors.HasPostings(order.OrderNumber);
        }

        var orderId = order.Id;
        if (await subcontracts.AnyAsync(
            s => s.ProductionOrderId == orderId && (s.Status == ManufacturingSubcontractStatuses.Sent || s.Status == ManufacturingSubcontractStatuses.PartiallyReceived),
            cancellationToken).ConfigureAwait(false))
        {
            throw ShopControlErrors.SubcontractOpen();
        }

        store.Transition(order, ManufacturingProductionOrder.Cancelled);
        order.Notes = (string.IsNullOrEmpty(order.Notes) ? string.Empty : order.Notes + "\n") + "Cancelled: " + request.Reason.Value;
        await reservations.ReleaseAllAsync(id, cancellationToken).ConfigureAwait(false);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
