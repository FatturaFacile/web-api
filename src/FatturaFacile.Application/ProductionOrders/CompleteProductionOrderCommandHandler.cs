// <copyright file="CompleteProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="CompleteProductionOrderCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="reservations">The reservations.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteProductionOrderCommandHandler(
    ProductionOrderStore store,
    ProductionReservations reservations,
    ProductionOrderReader reader,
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
        store.Transition(order, ManufacturingProductionOrder.Completed);
        await reservations.ReleaseAllAsync(order.Id, cancellationToken).ConfigureAwait(false);
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
