// <copyright file="ListRpTargetsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpTargetsQuery"/>.</summary>
/// <param name="targets">The targets.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListRpTargetsQueryHandler(
    IRepository<RpUtilizationTarget> targets,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListRpTargetsQuery, GridResult<RpTargetDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RpTargetDto>> Handle(ListRpTargetsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RpTargetDto>> HandleCoreAsync(ListRpTargetsQuery request, CancellationToken cancellationToken)
    {
        var ordered = targets.Query().OrderBy(t => t.DepartmentId).ThenBy(t => t.CostCenterId).ThenBy(t => t.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RpTargetColumns.Map, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<RpTargetDto>);
    }
}
