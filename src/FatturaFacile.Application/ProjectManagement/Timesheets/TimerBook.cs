// <copyright file="TimerBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The timer of the caller: reading it and turning it into hours of the week.</summary>
/// <param name="timers">The running timers.</param>
/// <param name="entries">The time entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="sheets">The weekly sheets.</param>
/// <param name="people">The person rules.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class TimerBook(
    IRepository<PrjActiveTimer> timers,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects,
    IRepository<PrjWbsNode> nodes,
    WeeklyTimesheets sheets,
    TimesheetAccess people,
    IMapper mapper,
    TimeProvider clock)
{
    /// <summary>Gets the current instant.</summary>
    public DateTime Now => clock.GetUtcNow().UtcDateTime;

    /// <summary>Loads the timer of the caller.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked timer, when one runs.</returns>
    public async Task<PrjActiveTimer?> CurrentAsync(CancellationToken cancellationToken)
    {
        var me = people.Me();
        var found = await timers.ListAsync(t => t.EmployeeUserId == me, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await timers.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Loads the timer of the caller, which must exist.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The timer.</returns>
    /// <exception cref="ConflictException">No timer is running.</exception>
    public async Task<PrjActiveTimer> RequireAsync(CancellationToken cancellationToken) =>
        await CurrentAsync(cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.NoTimer();

    /// <summary>Describes a timer with the names of its project and node.</summary>
    /// <param name="timer">The timer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<TimerDto> DescribeAsync(PrjActiveTimer timer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(timer);
        return DescribeCoreAsync(timer, cancellationToken);
    }

    /// <summary>Rounds the time up to whole minutes, adds it to the week and removes the timer.</summary>
    /// <param name="timer">The timer.</param>
    /// <param name="description">The note replacing the one of the start.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The logged entry.</returns>
    public Task<TimeEntryDto> LogAsync(PrjActiveTimer timer, string? description, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(timer);
        return LogCoreAsync(timer, description, cancellationToken);
    }

    private async Task<TimerDto> DescribeCoreAsync(PrjActiveTimer timer, CancellationToken cancellationToken)
    {
        var project = await projects.GetByIdAsync(timer.ProjectId, cancellationToken).ConfigureAwait(false);
        var node = timer.WbsNodeId is { } nodeId ? await nodes.GetByIdAsync(nodeId, cancellationToken).ConfigureAwait(false) : null;
        var now = Now;
        return mapper.Map<TimerDto>(timer) with
        {
            ProjectName = project?.Name,
            ProjectNumber = project?.ProjectNumber,
            WbsName = node?.Title,
            ElapsedSeconds = timer.ElapsedSeconds(now),
            ServerTime = now,
        };
    }

    private async Task<TimeEntryDto> LogCoreAsync(PrjActiveTimer timer, string? description, CancellationToken cancellationToken)
    {
        var now = Now;
        var minutes = Math.Ceiling(Math.Max(1, timer.ElapsedSeconds(now)) / 60m);
        var hours = Math.Max(0.01m, CostFigures.Amount(Math.Min(minutes / 60m, 24m)));
        var date = DateOnly.FromDateTime(now);
        var period = await sheets.OpenAsync(timer.EmployeeUserId, IsoWeek.From(date), cancellationToken).ConfigureAwait(false);
        var project = await sheets.ProjectForTimeAsync(timer.ProjectId, "project_id", cancellationToken).ConfigureAwait(false);
        var existing = await sheets.EntriesAsync(period.Id, cancellationToken).ConfigureAwait(false);

        // The node may have been deleted while the timer ran.
        var nodeId = timer.WbsNodeId is { } id && await nodes.AnyAsync(n => n.Id == id, cancellationToken).ConfigureAwait(false) ? id : (Guid?)null;
        var key = new TimesheetRowKey(project.Id, nodeId, timer.ActivityTypeCode, timer.IsBillable);
        var current = existing.FirstOrDefault(e => e.WorkDate == date && TimesheetRowKey.Of(e) == key);
        var total = (current?.HoursWorked ?? 0m) + hours;
        var note = description ?? timer.Description ?? current?.WorkSummary;
        var entryId = await sheets.UpsertAsync(period, project, key, date, total, note, existing, cancellationToken).ConfigureAwait(false);
        timers.Remove(timer);
        await sheets.TotalAsync(period, cancellationToken).ConfigureAwait(false);
        var entry = await entries.GetByIdAsync(entryId, cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.EntryNotFound();
        return mapper.Map<TimeEntryDto>(entry);
    }
}
