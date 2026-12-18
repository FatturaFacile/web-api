// <copyright file="RpAllocationViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Turns allocations, and the outcome of a booking command, into views with the names of what they point at.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="employees">The employees.</param>
/// <param name="projects">The projects.</param>
/// <param name="tasks">The project tasks.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RpAllocationViews(
    IRepository<RpResourceAllocation> allocations,
    IRepository<Employee> employees,
    IRepository<PrjProject> projects,
    IRepository<PrjTask> tasks,
    IMapper mapper)
{
    /// <summary>Builds the views in the order of the allocations.</summary>
    /// <param name="found">The allocations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<RpAllocationDto>> BuildAsync(IReadOnlyList<RpResourceAllocation> found, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(found);
        return BuildCoreAsync(found, cancellationToken);
    }

    /// <summary>Builds the view of the outcome of a booking command, from the allocations as they are stored after it.</summary>
    /// <param name="writtenIds">The allocations written, the first one is the one the user acted on.</param>
    /// <param name="overload">The overload left.</param>
    /// <param name="warnings">The non blocking findings.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<RpAllocationOutcomeDto> OutcomeAsync(
        IReadOnlyList<Guid> writtenIds,
        RpOverloadDto overload,
        IReadOnlyList<RpIssueDto> warnings,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(writtenIds);
        return OutcomeCoreAsync(writtenIds, overload, warnings, cancellationToken);
    }

    private async Task<IReadOnlyList<RpAllocationDto>> BuildCoreAsync(IReadOnlyList<RpResourceAllocation> found, CancellationToken cancellationToken)
    {
        if (found.Count == 0)
        {
            return [];
        }

        var employeeIds = found.Select(a => a.EmployeeId).Distinct().ToList();
        var projectIds = found.Select(a => a.ProjectId).OfType<Guid>().Distinct().ToList();
        var nodeIds = found.Select(a => a.WbsNodeId).OfType<Guid>().Distinct().ToList();
        var names = (await employees.ListAsync(e => employeeIds.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id, e => e.FullName);
        var projectNames = await ProjectNamesAsync(projectIds, cancellationToken).ConfigureAwait(false);
        var nodeTitles = await NodeTitlesAsync(nodeIds, cancellationToken).ConfigureAwait(false);

        return
        [
            .. found.Select(a => mapper.Map<RpAllocationDto>(a) with
            {
                EmployeeName = names.GetValueOrDefault(a.EmployeeId),
                ProjectName = a.ProjectId is { } project ? projectNames.GetValueOrDefault(project) : null,
                WbsNodeTitle = a.WbsNodeId is { } node ? nodeTitles.GetValueOrDefault(node) : null,
            }),
        ];
    }

    private async Task<RpAllocationOutcomeDto> OutcomeCoreAsync(
        IReadOnlyList<Guid> writtenIds,
        RpOverloadDto overload,
        IReadOnlyList<RpIssueDto> warnings,
        CancellationToken cancellationToken)
    {
        var stored = (await allocations.ListAsync(a => writtenIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var built = await BuildCoreAsync([.. writtenIds.Select(id => stored[id])], cancellationToken).ConfigureAwait(false);
        return new RpAllocationOutcomeDto(built[0], built, overload, warnings);
    }

    private async Task<Dictionary<Guid, string>> ProjectNamesAsync(List<Guid> projectIds, CancellationToken cancellationToken)
    {
        return projectIds.Count == 0
            ? []
            : (await projects.ListAsync(p => projectIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.Name);
    }

    private async Task<Dictionary<Guid, string>> NodeTitlesAsync(List<Guid> nodeIds, CancellationToken cancellationToken)
    {
        return nodeIds.Count == 0
            ? []
            : (await tasks.ListAsync(t => nodeIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Title);
    }
}
