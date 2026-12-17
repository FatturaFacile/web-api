// <copyright file="GetMrpRunQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Handles <see cref="GetMrpRunQuery"/>.</summary>
/// <param name="runs">The runs.</param>
/// <param name="plannedOrders">The planned orders.</param>
/// <param name="shortages">The shortages.</param>
/// <param name="reader">The item names.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetMrpRunQueryHandler(
    IRepository<ManufacturingMrpRun> runs,
    IRepository<ManufacturingMrpPlannedOrder> plannedOrders,
    IRepository<ManufacturingMrpShortage> shortages,
    PlanningItemNames reader,
    IMapper mapper) : IRequestHandler<GetMrpRunQuery, MrpRunDto>
{
    /// <inheritdoc/>
    public Task<MrpRunDto> Handle(GetMrpRunQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MrpRunDto> HandleCoreAsync(GetMrpRunQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PlanningErrors.RunNotFound();
        var orders = await plannedOrders.ListAsync(o => o.MrpRunId == request.Id, cancellationToken).ConfigureAwait(false);
        var missing = await shortages.ListAsync(s => s.MrpRunId == request.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<MrpRunDto>(run) with
        {
            PlannedOrders = await reader.DescribeAsync([.. orders.OrderBy(o => o.DueDate).ThenBy(o => o.PlannedOrderNumber, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false),
            Shortages = await reader.DescribeAsync([.. missing.OrderBy(s => s.RequiredDate).ThenBy(s => s.Id)], cancellationToken).ConfigureAwait(false),
        };
    }
}
