// <copyright file="ProjectBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>Loads projects and builds their answers.</summary>
/// <param name="projects">The projects.</param>
/// <param name="phases">The phases.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ProjectBook(IRepository<PrjProject> projects, IRepository<PrjPhase> phases, IRepository<PrjMilestone> milestones, IMapper mapper)
{
    /// <summary>Loads a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loaded record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The project does not exist.</exception>
    public async Task<PrjProject> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await projects.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.ProjectNotFound();

    /// <summary>Builds the answer of a list row.</summary>
    /// <param name="project">The project.</param>
    /// <returns>The answer without phases and milestones.</returns>
    public ProjectDto Summarize(PrjProject project)
    {
        ArgumentNullException.ThrowIfNull(project);
        return mapper.Map<ProjectDto>(project) with
        {
            NonWorkingDates = project.NonWorkingDates is null ? [] : JsonSerializer.Deserialize<string[]>(project.NonWorkingDates) ?? [],
        };
    }

    /// <summary>Builds the answer of one project.</summary>
    /// <param name="project">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with phases and milestones.</returns>
    public Task<ProjectDto> DescribeAsync(PrjProject project, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(project);
        return ComposeAsync(project, cancellationToken);
    }

    private async Task<ProjectDto> ComposeAsync(PrjProject project, CancellationToken cancellationToken)
    {
        var foundPhases = await phases.ListAsync(p => p.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        var foundMilestones = await milestones.ListAsync(m => m.ProjectId == project.Id, cancellationToken).ConfigureAwait(false);
        return Summarize(project) with
        {
            Phases = mapper.Map<List<ProjectPhaseDto>>(foundPhases.OrderBy(p => p.SequenceOrder).ToList()),
            Milestones = mapper.Map<List<ProjectMilestoneDto>>(foundMilestones.OrderBy(m => m.MilestoneDate).ToList()),
        };
    }
}
