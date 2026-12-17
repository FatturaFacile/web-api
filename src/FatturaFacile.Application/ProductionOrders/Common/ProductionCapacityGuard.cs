// <copyright file="ProductionCapacityGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.WorkCenters;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>The finite capacity check of a move of an order.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="routings">The routing reader.</param>
/// <param name="capacity">The work center calendars.</param>
public sealed class ProductionCapacityGuard(
    IRepository<ManufacturingWorkCenter> centers,
    RoutingReader routings,
    WorkCenterCapacityPlanner capacity)
{
    /// <summary>Refuses a window whose free hours cannot hold the order; its own booking inside the window is no conflict.</summary>
    /// <param name="order">The order.</param>
    /// <param name="open">The operations of a released order not yet completed.</param>
    /// <param name="from">The new start.</param>
    /// <param name="to">The new end.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureFitsAsync(ManufacturingProductionOrder order, IReadOnlyList<ProductionOrderOperation> open, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(open);
        return EnsureFitsCoreAsync(order, open, from, to, cancellationToken);
    }

    private async Task EnsureFitsCoreAsync(ManufacturingProductionOrder order, IReadOnlyList<ProductionOrderOperation> open, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var demand = new Dictionary<Guid, decimal>();
        var own = new Dictionary<Guid, decimal>();
        foreach (var operation in open.Where(o => !o.IsSubcontracted))
        {
            var center = operation.WorkCenterId;
            demand[center] = demand.GetValueOrDefault(center) + operation.PlannedSetupMinutes + operation.PlannedRunMinutes;
            if (operation.ScheduledDate is { } day && day >= from && day <= to)
            {
                own[center] = own.GetValueOrDefault(center) + operation.RemainingMinutes;
            }
        }

        if (open.Count == 0 && order.RoutingId is { } routingId)
        {
            foreach (var step in (await routings.ListOperationsAsync(routingId, cancellationToken).ConfigureAwait(false)).Where(s => !s.IsSubcontracted))
            {
                demand[step.WorkCenterId] = demand.GetValueOrDefault(step.WorkCenterId) + step.MachineMinutesFor(order.TargetQuantity);
            }
        }

        foreach (var (centerId, minutes) in demand)
        {
            if (await centers.GetByIdAsync(centerId, cancellationToken).ConfigureAwait(false) is not { } center)
            {
                continue;
            }

            var days = await capacity.ListAsync(center, from, to, cancellationToken).ConfigureAwait(false);
            var others = Math.Max(0m, days.Sum(d => d.LoadHours) - (own.GetValueOrDefault(centerId) / 60m));
            var free = Math.Max(0m, days.Sum(d => d.AvailableHours) - others);
            var needed = minutes / 60m;
            if (needed > free + 0.005m)
            {
                throw ProductionOrderErrors.Overloaded(center.WorkCenterCode, ProductionAmounts.Money(needed), ProductionAmounts.Money(free));
            }
        }
    }
}
