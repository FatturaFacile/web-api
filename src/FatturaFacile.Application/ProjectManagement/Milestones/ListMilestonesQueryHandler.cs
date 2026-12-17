// <copyright file="ListMilestonesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Milestones;

/// <summary>Handles <see cref="ListMilestonesQuery"/>.</summary>
/// <param name="projects">The project book.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMilestonesQueryHandler(
    ProjectBook projects,
    IRepository<PrjMilestone> milestones,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListMilestonesQuery, GridResult<ProjectMilestoneDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ProjectMilestoneDto>> Handle(ListMilestonesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ProjectMilestoneDto>> HandleCoreAsync(ListMilestonesQuery request, CancellationToken cancellationToken)
    {
        var project = await projects.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        var ordered = milestones.Query().Where(x => x.ProjectId == project.Id).OrderBy(x => x.MilestoneDate).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, MilestoneListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<ProjectMilestoneDto>);
    }
}
