// <copyright file="ListScheduleGroupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="ListScheduleGroupsQuery"/>.</summary>
/// <param name="groups">The groups.</param>
/// <param name="versions">The versions of the rules.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListScheduleGroupsQueryHandler(IRepository<ScheduleGroup> groups, IRepository<ScheduleGroupRule> versions, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListScheduleGroupsQuery, GridResult<ScheduleGroupDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ScheduleGroupDto>> Handle(ListScheduleGroupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ScheduleGroupDto>> HandleCoreAsync(ListScheduleGroupsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(groups.Query().OrderBy(x => x.Name), OvertimeRuleListing.Groups, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = (result.Page?.Items ?? []).Select(x => x.Id).ToList();
        var found = new List<ScheduleGroupRule>();
        if (ids.Count > 0)
        {
            found.AddRange(await versions.ListAsync(x => ids.Contains(x.ScheduleGroupId), cancellationToken).ConfigureAwait(false));
        }

        var byGroup = found.OrderByDescending(x => x.ValidFrom).ToLookup(x => x.ScheduleGroupId);
        return result.Map(x => mapper.Map<ScheduleGroupDto>(x) with { Rules = [.. byGroup[x.Id].Select(mapper.Map<ScheduleGroupRuleDto>)] });
    }
}
