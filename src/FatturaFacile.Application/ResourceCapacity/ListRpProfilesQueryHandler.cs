// <copyright file="ListRpProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpProfilesQuery"/>.</summary>
/// <param name="profiles">The profiles.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="views">The views.</param>
public sealed class ListRpProfilesQueryHandler(
    IRepository<RpEmployeeSkillProfile> profiles,
    IGridQuery gridQuery,
    RpProfileViews views) : IRequestHandler<ListRpProfilesQuery, GridResult<RpProfileDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RpProfileDto>> Handle(ListRpProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RpProfileDto>> HandleCoreAsync(ListRpProfilesQuery request, CancellationToken cancellationToken)
    {
        var source = profiles.Query();
        if (RpFilters.Id(request.EmployeeId) is { } employeeId)
        {
            source = source.Where(p => p.EmployeeId == employeeId);
        }

        if (RpFilters.Id(request.SkillId) is { } skillId)
        {
            source = source.Where(p => p.SkillId == skillId);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderBy(p => p.Id), RpProfileColumns.Map, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<RpProfileDto>(result.Values!);
        }

        var page = result.Page!;
        var built = await views.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var byId = built.ToDictionary(p => p.Id);
        return result.Map(p => byId[p.Id]);
    }
}
