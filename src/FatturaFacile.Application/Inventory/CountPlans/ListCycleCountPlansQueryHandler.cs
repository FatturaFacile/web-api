// <copyright file="ListCycleCountPlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="ListCycleCountPlansQuery"/> (the legacy "CycleCountController::index").
/// </summary>
/// <param name="plans">The cycle count plans.</param>
public sealed class ListCycleCountPlansQueryHandler(IRepository<CycleCountPlan> plans)
    : IRequestHandler<ListCycleCountPlansQuery, IReadOnlyList<CycleCountPlanDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CycleCountPlanDto>> Handle(ListCycleCountPlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CycleCountPlanDto>> HandleCoreAsync(ListCycleCountPlansQuery request, CancellationToken cancellationToken)
    {
        var warehouseId = request.WarehouseId ?? Guid.Empty;
        var found = request.WarehouseFilterRequested
            ? await plans.ListAsync(p => p.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false)
            : await plans.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(p => p.Name, StringComparer.Ordinal).ThenBy(p => p.Id).Select(CycleCountPlanDto.From)];
    }
}
