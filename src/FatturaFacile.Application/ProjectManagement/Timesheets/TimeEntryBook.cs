// <copyright file="TimeEntryBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The rules of hours logged one by one, shared by the commands on a single entry.</summary>
/// <param name="entries">The time entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="sheets">The weekly sheets.</param>
/// <param name="access">The project rights.</param>
/// <param name="people">The person rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class TimeEntryBook(
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects,
    IRepository<PrjTask> tasks,
    WeeklyTimesheets sheets,
    PrjAccess access,
    TimesheetAccess people,
    IUnitOfWork unitOfWork)
{
    private const decimal MaxHoursPerDay = 24m;

    /// <summary>Loads an entry.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked entry.</returns>
    /// <exception cref="EntityNotFoundException">The entry does not exist.</exception>
    public async Task<PrjTimeEntry> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await entries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.EntryNotFound();

    /// <summary>Loads the project of an entry.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked row.</returns>
    /// <exception cref="EntityNotFoundException">The project does not exist.</exception>
    public async Task<PrjProject> ProjectAsync(Guid id, CancellationToken cancellationToken) =>
        await projects.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PrjErrors.ProjectNotFound();

    /// <summary>Loads an entry its author or a manager of the project may still change.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changeable row.</returns>
    /// <exception cref="ConflictException">The entry or its week is closed.</exception>
    public async Task<PrjTimeEntry> EditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var entry = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        if (!PrjTimesheetVocabulary.IsEditable(entry.Status))
        {
            throw TimesheetErrors.EntryLocked(entry.Status);
        }

        if (entry.UserId != people.Me())
        {
            var project = await ProjectAsync(entry.ProjectId, cancellationToken).ConfigureAwait(false);
            await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        }

        _ = await OpenWeekAsync(entry.UserId, entry.WorkDate, cancellationToken).ConfigureAwait(false);
        return entry;
    }

    /// <summary>Refuses a week that is submitted, approved or locked.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="date">A day of the week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The week, when one exists.</returns>
    /// <exception cref="ConflictException">The week is closed.</exception>
    public async Task<PrjTimesheetPeriod?> OpenWeekAsync(Guid userId, DateOnly date, CancellationToken cancellationToken)
    {
        var period = await sheets.FindAsync(userId, IsoWeek.From(date), cancellationToken).ConfigureAwait(false);
        return period is null || PrjTimesheetVocabulary.IsEditable(period.Status) ? period : throw TimesheetErrors.Locked(period.Status);
    }

    /// <summary>Refuses a task of another project.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="taskId">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The task belongs to another project.</exception>
    public async Task CheckTaskAsync(Guid projectId, Guid? taskId, CancellationToken cancellationToken)
    {
        if (taskId is { } id && !await tasks.AnyAsync(t => t.Id == id && t.ProjectId == projectId, cancellationToken).ConfigureAwait(false))
        {
            throw CostingErrors.TaskNotInProject("task_id");
        }
    }

    /// <summary>Saves, checks the day of the person and recomputes the totals of the touched weeks.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="date">The day written.</param>
    /// <param name="periodIds">The weeks whose totals changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">The day exceeds 24 hours.</exception>
    public Task SettleAsync(Guid userId, DateOnly date, IEnumerable<Guid?> periodIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(periodIds);
        return SettleCoreAsync(userId, date, periodIds, cancellationToken);
    }

    private async Task SettleCoreAsync(Guid userId, DateOnly date, IEnumerable<Guid?> periodIds, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var day = await entries.ListAsync(e => e.UserId == userId && e.WorkDate == date, cancellationToken).ConfigureAwait(false);
        if (day.Sum(e => e.HoursWorked) > MaxHoursPerDay)
        {
            throw TimesheetErrors.DayExceeds24();
        }

        foreach (var periodId in periodIds.Where(id => id.HasValue).Distinct())
        {
            var period = await sheets.RequireAsync(periodId!.Value, cancellationToken).ConfigureAwait(false);
            await sheets.TotalAsync(period, cancellationToken).ConfigureAwait(false);
        }
    }
}
