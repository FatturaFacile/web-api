// <copyright file="ListOnboardingChecklistsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>Handles <see cref="ListOnboardingChecklistsQuery"/>.</summary>
/// <param name="checklists">The checklists.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOnboardingChecklistsQueryHandler(IRepository<OnboardingChecklist> checklists, IRepository<OnboardingTask> tasks, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListOnboardingChecklistsQuery, GridResult<OnboardingChecklistDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<OnboardingChecklistDto>> Handle(ListOnboardingChecklistsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OnboardingChecklistDto>> HandleCoreAsync(ListOnboardingChecklistsQuery request, CancellationToken cancellationToken)
    {
        var query = checklists.Query().Where(x => x.Kind == OnboardingKinds.Onboarding);
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(x => x.EmployeeId == employeeId);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id), OnboardingListing.Checklists, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var ids = (result.Page?.Items ?? []).Select(x => x.Id).ToList();
        var found = ids.Count == 0 ? [] : await tasks.ListAsync(x => ids.Contains(x.OnboardingChecklistId), cancellationToken).ConfigureAwait(false);
        var byChecklist = found.OrderBy(x => x.SortOrder).ThenBy(x => x.Id).ToLookup(x => x.OnboardingChecklistId);
        return result.Map(x => mapper.Map<OnboardingChecklistDto>(x) with { Tasks = [.. byChecklist[x.Id].Select(mapper.Map<OnboardingTaskDto>)] });
    }
}
