// <copyright file="RpPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// The rules every booking command shares: the employee must have an active contract, the booking must point at an allocatable
/// project or an opportunity, the period must contain working days, and after a write the overload flags and the weekly
/// snapshots are brought up to date.
/// </summary>
/// <param name="directory">The resource directory.</param>
/// <param name="loader">The capacity loader.</param>
/// <param name="overload">The overload service.</param>
/// <param name="snapshots">The snapshot service.</param>
/// <param name="projects">The projects.</param>
/// <param name="tasks">The project tasks, the nodes of the work breakdown.</param>
public sealed class RpPlanner(
    RpResourceDirectory directory,
    RpCapacityLoader loader,
    RpOverloadService overload,
    RpSnapshotService snapshots,
    IRepository<PrjProject> projects,
    IRepository<PrjTask> tasks)
{
    private static readonly string[] AllocatableStatuses = [PrjVocabulary.Planned, PrjVocabulary.Approved, PrjVocabulary.Active];

    /// <summary>Checks that the end of a period does not precede its start.</summary>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <exception cref="BusinessRuleViolationException">The end precedes the start.</exception>
    public static void AssertPeriod(DateOnly start, DateOnly end)
    {
        if (end < start)
        {
            throw RpErrors.InvalidPeriod(start, end);
        }
    }

    /// <summary>The employee as a resource on a day.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="day">The day the contract must cover.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    /// <exception cref="BusinessRuleViolationException">The employee has no active contract.</exception>
    public async Task<RpResource> ResourceAsync(Guid employeeId, DateOnly day, CancellationToken cancellationToken)
    {
        var found = await directory.ResourcesAsync([employeeId], departmentId: null, day, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw RpErrors.EmployeeNotPlannable(employeeId);
    }

    /// <summary>The hours a booking adds over the period; a period without a working day cannot be booked.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="hoursPerDay">The hours per day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hours.</returns>
    /// <exception cref="BusinessRuleViolationException">The period has no working day.</exception>
    public Task<decimal> TotalHoursAsync(RpResource resource, DateOnly start, DateOnly end, decimal hoursPerDay, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return TotalHoursCoreAsync(resource, start, end, hoursPerDay, cancellationToken);
    }

    /// <summary>
    /// A committed booking needs an allocatable project; a tentative one a project or an opportunity; a work breakdown node must
    /// belong to the project.
    /// </summary>
    /// <param name="committed">Whether the booking is committed.</param>
    /// <param name="projectId">The project.</param>
    /// <param name="wbsNodeId">The work breakdown node.</param>
    /// <param name="opportunityId">The opportunity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="BusinessRuleViolationException">The references do not make an allocatable booking.</exception>
    public async Task AssertReferencesAsync(bool committed, Guid? projectId, Guid? wbsNodeId, Guid? opportunityId, CancellationToken cancellationToken)
    {
        if (committed && projectId is null)
        {
            throw RpErrors.HardBookingNeedsProject();
        }

        if (!committed && projectId is null && opportunityId is null)
        {
            throw RpErrors.SoftBookingNeedsReference();
        }

        if (projectId is { } project)
        {
            var found = await projects.GetByIdAsync(project, cancellationToken).ConfigureAwait(false);
            if (found is null || !AllocatableStatuses.Contains(found.Status, StringComparer.Ordinal))
            {
                throw RpErrors.ProjectNotAllocatable(project, found?.Status);
            }
        }

        if (wbsNodeId is { } node)
        {
            var task = await tasks.GetByIdAsync(node, cancellationToken).ConfigureAwait(false);
            if (task is null || projectId is null || task.ProjectId != projectId)
            {
                throw RpErrors.WbsNodeNotInProject(node);
            }
        }
    }

    /// <summary>Refreshes the overload flags and the weekly snapshots of the employees over the window a write touched.</summary>
    /// <param name="employeeIds">The employees.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SynchroniseAsync(IReadOnlyCollection<Guid> employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employeeIds);
        return SynchroniseCoreAsync(employeeIds, from, to, cancellationToken);
    }

    /// <summary>The overload of an employee over a window.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<RpOverloadDto> OverloadOfAsync(Guid employeeId, DateOnly from, DateOnly to, CancellationToken cancellationToken) =>
        overload.ReportAsync(employeeId, from, to, cancellationToken);

    /// <summary>What the overload of the employee would be with an extra booking (nothing is written).</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="extra">The extra booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<RpOverloadDto> SimulateAsync(RpResource resource, RpPlannedBooking extra, CancellationToken cancellationToken) =>
        overload.SimulateAsync(resource, extra, cancellationToken);

    private async Task<decimal> TotalHoursCoreAsync(RpResource resource, DateOnly start, DateOnly end, decimal hoursPerDay, CancellationToken cancellationToken)
    {
        var total = await loader.TotalHoursAsync(resource, start, end, hoursPerDay, cancellationToken).ConfigureAwait(false);
        return total > 0m ? total : throw RpErrors.NoWorkingDays(resource.EmployeeId);
    }

    private async Task SynchroniseCoreAsync(IReadOnlyCollection<Guid> employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var distinct = employeeIds.Distinct().ToList();
        await overload.RefreshAsync(distinct, from, to, cancellationToken).ConfigureAwait(false);
        _ = await snapshots.SyncAsync(distinct, from, to, cancellationToken).ConfigureAwait(false);
    }
}
