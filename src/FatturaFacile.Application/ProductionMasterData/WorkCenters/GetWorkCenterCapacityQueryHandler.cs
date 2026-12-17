// <copyright file="GetWorkCenterCapacityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Reads the capacity of a work center.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="planner">The planner.</param>
public sealed class GetWorkCenterCapacityQueryHandler(IRepository<ManufacturingWorkCenter> centers, WorkCenterCapacityPlanner planner)
    : IRequestHandler<GetWorkCenterCapacityQuery, IReadOnlyList<CapacityDayDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CapacityDayDto>> Handle(GetWorkCenterCapacityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CapacityDayDto>> HandleCoreAsync(GetWorkCenterCapacityQuery request, CancellationToken cancellationToken)
    {
        var center = await centers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.WorkCenterNotFound();
        var from = DateOnly.ParseExact(request.From!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var to = DateOnly.ParseExact(request.To!, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        return await planner.ListAsync(center, from, to, cancellationToken).ConfigureAwait(false);
    }
}
