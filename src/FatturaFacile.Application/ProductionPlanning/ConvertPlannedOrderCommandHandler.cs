// <copyright file="ConvertPlannedOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="ConvertPlannedOrderCommand"/>.</summary>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="sender">The mediator.</param>
public sealed class ConvertPlannedOrderCommandHandler(
    IRepository<ManufacturingMrpPlannedOrder> plannedOrders,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    ISender sender) : IRequestHandler<ConvertPlannedOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(ConvertPlannedOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(ConvertPlannedOrderCommand request, CancellationToken cancellationToken)
    {
        var planned = await plannedOrders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlanningErrors.PlannedOrderNotFound();
        if (!string.Equals(planned.OrderType, "make", StringComparison.Ordinal))
        {
            throw PlanningErrors.NotMake();
        }

        if (!string.Equals(planned.Status, ManufacturingMrpPlannedOrder.Planned, StringComparison.Ordinal))
        {
            throw PlanningErrors.NotOpen();
        }

        var order = await sender.Send(
            new CreateProductionOrderCommand
            {
                MfgItemId = new(planned.ItemId),
                TargetQuantity = new(planned.Quantity),
                PlannedStartDate = new(planned.StartDate),
                PlannedEndDate = new(planned.DueDate),
                BomId = new(planned.BomId),
                RoutingId = new(planned.RoutingId),
            },
            cancellationToken).ConfigureAwait(false);
        planned.Status = ManufacturingMrpPlannedOrder.Converted;
        planned.ConvertedOrderId = order.Id;
        planned.ConvertedAt = clock.UtcNow;
        planned.ConvertedBy = currentUser.UserId;
        plannedOrders.Update(planned);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return order;
    }
}
