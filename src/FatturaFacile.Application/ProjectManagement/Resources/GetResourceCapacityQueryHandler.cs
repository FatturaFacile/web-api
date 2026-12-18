// <copyright file="GetResourceCapacityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Timesheets;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>
/// Handles <see cref="GetResourceCapacityQuery"/>: the open assignments of the company, per person and week, against the
/// weekly capacity of the person's resource profile (a standard 40 hour week without one).
/// </summary>
/// <param name="assignments">The task assignments.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="projects">The projects.</param>
/// <param name="resources">The resource profiles.</param>
/// <param name="memberships">The members of the company.</param>
/// <param name="tenants">The current company.</param>
/// <param name="staff">The people.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class GetResourceCapacityQueryHandler(
    IRepository<PrjTaskAssignment> assignments,
    IRepository<PrjTask> tasks,
    IRepository<PrjProject> projects,
    IRepository<PrjResource> resources,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants,
    TimesheetStaff staff) : IRequestHandler<GetResourceCapacityQuery, IReadOnlyList<PersonCapacityDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PersonCapacityDto>> Handle(GetResourceCapacityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly Day(string? value) => DateOnly.ParseExact(value!, "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<IReadOnlyList<PersonCapacityDto>> HandleCoreAsync(GetResourceCapacityQuery request, CancellationToken cancellationToken)
    {
        var from = IsoWeek.From(Day(request.From)).Start;
        var to = IsoWeek.From(Day(request.To)).End;
        var person = request.UserId;
        if (person is { } userId
            && (tenants.TenantId is not { } tenantId || !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false)))
        {
            throw ResourceErrors.UnknownPerson();
        }

        var load = await LoadAsync(from, to, person, cancellationToken).ConfigureAwait(false);
        var people = person is { } only ? [only] : load.Keys.ToList();
        var capacities = await CapacitiesAsync(people, cancellationToken).ConfigureAwait(false);
        var names = await staff.NamesAsync(people, cancellationToken).ConfigureAwait(false);
        var report = new List<PersonCapacityDto>(people.Count);
        foreach (var id in people)
        {
            var hasProfile = capacities.TryGetValue(id, out var weekly);
            var weeks = CapacityLoad.Weeks(load.TryGetValue(id, out var own) ? own : [], hasProfile ? weekly : CapacityLoad.DefaultWeeklyCapacity, from, to);
            report.Add(new PersonCapacityDto
            {
                UserId = id,
                UserName = names.GetValueOrDefault(id),
                CapacitySource = hasProfile ? "resource_profile" : "default",
                Weeks = weeks,
                OverAllocatedWeeks = weeks.Count(w => w.IsOverAllocated),
            });
        }

        return [.. report.OrderBy(p => p.UserName, StringComparer.Ordinal).ThenBy(p => p.UserId)];
    }

    private async Task<Dictionary<Guid, Dictionary<DateOnly, decimal>>> LoadAsync(DateOnly from, DateOnly to, Guid? person, CancellationToken cancellationToken)
    {
        var open = await tasks
            .ListAsync(t => t.PlannedStartDate <= to && t.PlannedEndDate >= from && t.Status != PrjVocabulary.TaskCompleted, cancellationToken)
            .ConfigureAwait(false);
        var projectIds = open.Select(t => t.ProjectId).Distinct().ToList();
        var live = (await projects.ListAsync(p => projectIds.Contains(p.Id), cancellationToken).ConfigureAwait(false))
            .Where(p => !PrjVocabulary.FinalStatuses.Contains(p.Status, StringComparer.Ordinal) && !string.Equals(p.Status, PrjVocabulary.Completed, StringComparison.Ordinal))
            .Select(p => p.Id)
            .ToHashSet();
        var byTask = open.Where(t => live.Contains(t.ProjectId)).ToDictionary(t => t.Id);
        var taskIds = byTask.Keys.ToList();
        var found = await assignments.ListAsync(a => taskIds.Contains(a.TaskId) && (person == null || a.UserId == person), cancellationToken).ConfigureAwait(false);
        var load = new Dictionary<Guid, Dictionary<DateOnly, decimal>>();
        foreach (var assignment in found)
        {
            var task = byTask[assignment.TaskId];
            if (!load.TryGetValue(assignment.UserId, out var weeks))
            {
                weeks = [];
                load[assignment.UserId] = weeks;
            }

            CapacityLoad.Spread(weeks, assignment.AllocatedHours, task.PlannedStartDate, task.PlannedEndDate, from, to);
        }

        return load;
    }

    private async Task<Dictionary<Guid, decimal>> CapacitiesAsync(IReadOnlyList<Guid> people, CancellationToken cancellationToken)
    {
        var profiles = await resources.ListAsync(r => people.Contains(r.UserId) && r.IsActive && r.WeeklyCapacityHours != null, cancellationToken).ConfigureAwait(false);
        return profiles.GroupBy(r => r.UserId).ToDictionary(g => g.Key, g => g.First().WeeklyCapacityHours!.Value);
    }
}
