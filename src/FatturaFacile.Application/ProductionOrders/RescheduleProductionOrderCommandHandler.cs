// <copyright file="RescheduleProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="RescheduleProductionOrderCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="operations">The operations.</param>
/// <param name="guard">The capacity check.</param>
/// <param name="reader">The reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RescheduleProductionOrderCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderOperation> operations,
    ProductionCapacityGuard guard,
    ProductionOrderReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<RescheduleProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(RescheduleProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(RescheduleProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (order.Status is not (ManufacturingProductionOrder.Planned or ManufacturingProductionOrder.Released))
        {
            throw ProductionOrderErrors.Status(order.OrderNumber, order.Status);
        }

        var from = request.PlannedStartDate.Value!.Value;
        var to = request.PlannedEndDate.Value!.Value;
        var id = order.Id;
        var open = await operations.ListAsync(o => o.ProductionOrderId == id && o.Status != ProductionOrderOperation.Done, cancellationToken).ConfigureAwait(false);
        if (request.AllowOverload.Value != true)
        {
            await guard.EnsureFitsAsync(order, open, from, to, cancellationToken).ConfigureAwait(false);
        }

        // The operations of a released order keep their place relative to its start.
        var shift = from.DayNumber - order.PlannedStartDate.DayNumber;
        foreach (var operation in open.Where(o => shift != 0 && o.ScheduledDate is not null))
        {
            operation.ScheduledDate = operation.ScheduledDate!.Value.AddDays(shift);
            operations.Update(operation);
        }

        order.PlannedStartDate = from;
        order.PlannedEndDate = to;
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
