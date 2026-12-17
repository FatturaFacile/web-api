// <copyright file="ReschedulePlannedOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="ReschedulePlannedOrderCommand"/>.</summary>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="reader">The item names.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReschedulePlannedOrderCommandHandler(IRepository<ManufacturingMrpPlannedOrder> plannedOrders, PlanningItemNames reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ReschedulePlannedOrderCommand, MrpPlannedOrderDto>
{
    /// <inheritdoc/>
    public Task<MrpPlannedOrderDto> Handle(ReschedulePlannedOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrpPlannedOrderDto> HandleCoreAsync(ReschedulePlannedOrderCommand request, CancellationToken cancellationToken)
    {
        var planned = await plannedOrders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlanningErrors.PlannedOrderNotFound();
        if (!string.Equals(planned.Status, ManufacturingMrpPlannedOrder.Planned, StringComparison.Ordinal))
        {
            throw PlanningErrors.NotOpen();
        }

        planned.StartDate = request.StartDate.Value!.Value;
        planned.DueDate = request.DueDate.Value!.Value;
        plannedOrders.Update(planned);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.DescribeAsync([planned], cancellationToken).ConfigureAwait(false))[0];
    }
}
