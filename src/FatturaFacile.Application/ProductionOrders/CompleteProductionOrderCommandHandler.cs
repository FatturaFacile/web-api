// <copyright file="CompleteProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Application.ShopControl;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="CompleteProductionOrderCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="subcontracts">The subcontract orders.</param>
/// <param name="reader">The reader.</param>
/// <param name="inspections">The production inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteProductionOrderCommandHandler(
    ProductionOrderStore store,
    ProductionReservations reservations,
    IRepository<ManufacturingSubcontractOrder> subcontracts,
    ProductionOrderReader reader,
    ProductionInspections inspections,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(CompleteProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(CompleteProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        if (await subcontracts.AnyAsync(
            s => s.ProductionOrderId == orderId && (s.Status == ManufacturingSubcontractStatuses.Sent || s.Status == ManufacturingSubcontractStatuses.PartiallyReceived),
            cancellationToken).ConfigureAwait(false))
        {
            throw ShopControlErrors.SubcontractOpen();
        }

        store.Transition(order, ManufacturingProductionOrder.Completed);
        await reservations.ReleaseAllAsync(order.Id, cancellationToken).ConfigureAwait(false);
        store.Save(order);
        await inspections.OnCompletionAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
