// <copyright file="WeeklyTimesheets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The weekly periods and their entries.</summary>
/// <param name="periods">The periods.</param>
/// <param name="entries">The time entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="rates">The rates.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class WeeklyTimesheets(
    IRepository<PrjTimesheetPeriod> periods,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects,
    IRepository<PrjWbsNode> nodes,
    TimesheetRates rates,
    IUnitOfWork unitOfWork)
{
    private const decimal MaxHoursPerDay = 24m;

    /// <summary>Reads the week of a person, without creating it.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="week">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period, when it exists.</returns>
    public async Task<PrjTimesheetPeriod?> FindAsync(Guid userId, IsoWeek week, CancellationToken cancellationToken)
    {
        var iso = week.ToString();
        var found = await periods.ListAsync(p => p.EmployeeUserId == userId && p.WeekIso == iso, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : await periods.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a period.</summary>
    /// <param name="periodId">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored period.</returns>
    /// <exception cref="EntityNotFoundException">It does not exist.</exception>
    public async Task<PrjTimesheetPeriod> RequireAsync(Guid periodId, CancellationToken cancellationToken) =>
        await periods.GetByIdAsync(periodId, cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.PeriodNotFound();

    /// <summary>Opens a week for changes: creates it when missing and adopts the hours logged one by one.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="week">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The period.</returns>
    /// <exception cref="ConflictException">The state does not allow it.</exception>
    public async Task<PrjTimesheetPeriod> OpenAsync(Guid userId, IsoWeek week, CancellationToken cancellationToken)
    {
        var period = await FindAsync(userId, week, cancellationToken).ConfigureAwait(false);
        if (period is null)
        {
            period = new PrjTimesheetPeriod { EmployeeUserId = userId, WeekIso = week.ToString(), StartDate = week.Start, EndDate = week.End };
            await periods.AddAsync(period, cancellationToken).ConfigureAwait(false);
        }
        else if (!PrjTimesheetVocabulary.IsEditable(period.Status))
        {
            throw TimesheetErrors.Locked(period.Status);
        }

        var (start, end) = (week.Start, week.End);
        var stray = await entries
            .ListAsync(
                e => e.UserId == userId && e.TimesheetPeriodId == null && e.WorkDate >= start && e.WorkDate <= end
                    && (e.Status == PrjTimesheetVocabulary.EntryDraft || e.Status == PrjTimesheetVocabulary.EntryRejected),
                cancellationToken)
            .ConfigureAwait(false);
        foreach (var entry in stray)
        {
            entry.TimesheetPeriodId = period.Id;
            entries.Update(entry);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return period;
    }

    /// <summary>Lists the entries of a week that are not part of the weekly sheet.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="week">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    public Task<IReadOnlyList<PrjTimeEntry>> OutsideAsync(Guid userId, IsoWeek week, CancellationToken cancellationToken)
    {
        var (start, end) = (week.Start, week.End);
        return entries.ListAsync(e => e.UserId == userId && e.TimesheetPeriodId == null && e.WorkDate >= start && e.WorkDate <= end, cancellationToken);
    }

    /// <summary>Lists the entries of a week.</summary>
    /// <param name="periodId">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    public Task<IReadOnlyList<PrjTimeEntry>> EntriesAsync(Guid periodId, CancellationToken cancellationToken) =>
        entries.ListAsync(e => e.TimesheetPeriodId == periodId, cancellationToken);

    /// <summary>Deletes an entry, through the tracked instance when the context holds one.</summary>
    /// <param name="entryId">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task DeleteAsync(Guid entryId, CancellationToken cancellationToken)
    {
        if (await entries.GetByIdAsync(entryId, cancellationToken).ConfigureAwait(false) is { } tracked)
        {
            entries.Remove(tracked);
        }
    }

    /// <summary>Writes the hours of one cell, pricing them again only when something changed.</summary>
    /// <param name="period">The week.</param>
    /// <param name="project">The project.</param>
    /// <param name="key">The row.</param>
    /// <param name="date">The day.</param>
    /// <param name="hours">The hours.</param>
    /// <param name="description">What was done.</param>
    /// <param name="existing">The entries of the week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    /// <exception cref="FieldRuleViolationException">A rule is broken.</exception>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One cell of the grid.")]
    public Task<Guid> UpsertAsync(
        PrjTimesheetPeriod period,
        PrjProject project,
        TimesheetRowKey key,
        DateOnly date,
        decimal hours,
        string? description,
        IReadOnlyList<PrjTimeEntry> existing,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(existing);
        return UpsertCoreAsync(period, project, key, date, hours, description, existing, cancellationToken);
    }

    /// <summary>Reads a project that takes time.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="field">The field that names it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open project.</returns>
    /// <exception cref="FieldRuleViolationException">A rule is broken.</exception>
    /// <exception cref="ConflictException">The state does not allow it.</exception>
    public async Task<PrjProject> ProjectForTimeAsync(Guid projectId, string field, CancellationToken cancellationToken)
    {
        var project = await projects.GetByIdAsync(projectId, cancellationToken).ConfigureAwait(false) ?? throw TimesheetErrors.UnknownProject(field);
        return PrjVocabulary.FinalStatuses.Contains(project.Status, StringComparer.Ordinal)
            ? throw TimesheetErrors.ProjectClosedForTime(project.Status)
            : project;
    }

    /// <summary>Saves the changes, checks the day limit and writes the weekly totals.</summary>
    /// <param name="period">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FieldRuleViolationException">A rule is broken.</exception>
    public Task TotalAsync(PrjTimesheetPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return TotalCoreAsync(period, cancellationToken);
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One cell of the grid.")]
    private async Task<Guid> UpsertCoreAsync(
        PrjTimesheetPeriod period,
        PrjProject project,
        TimesheetRowKey key,
        DateOnly date,
        decimal hours,
        string? description,
        IReadOnlyList<PrjTimeEntry> existing,
        CancellationToken cancellationToken)
    {
        var current = existing.FirstOrDefault(e => e.WorkDate == date && TimesheetRowKey.Of(e) == key);
        if (current is not null && current.HoursWorked == hours && string.Equals(current.WorkSummary, description, StringComparison.Ordinal))
        {
            return current.Id;
        }

        var entry = current ?? new PrjTimeEntry
        {
            ProjectId = project.Id,
            UserId = period.EmployeeUserId,
            WorkDate = date,
            WbsNodeId = key.WbsNodeId,
            ActivityTypeCode = key.ActivityTypeCode,
            IsBillable = key.IsBillable,
            TimesheetPeriodId = period.Id,
        };
        var rate = new TimesheetRate(0m, 0m, Role: null);
        if (hours > 0m)
        {
            var node = key.WbsNodeId is { } nodeId ? await nodes.GetByIdAsync(nodeId, cancellationToken).ConfigureAwait(false) : null;
            rate = await rates.ResolveAsync(project, period.EmployeeUserId, node?.RequiredRole, date, key.IsBillable, cancellationToken).ConfigureAwait(false);
        }

        entry.HoursWorked = hours;
        entry.OvertimeHours = Math.Min(entry.OvertimeHours, hours);
        entry.WorkSummary = description;
        entry.Role = rate.Role;
        entry.CostRate = rate.Cost;
        entry.ChargeRate = rate.Charge;
        entry.TotalCost = CostFigures.Amount(hours * rate.Cost);
        entry.TotalCharge = CostFigures.Amount(hours * rate.Charge);
        if (current is null)
        {
            entry.AssignCompany(project.CompanyId);
            await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            entries.Update(entry);
        }

        return entry.Id;
    }

    private async Task TotalCoreAsync(PrjTimesheetPeriod period, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var (userId, start, end) = (period.EmployeeUserId, period.StartDate, period.EndDate);
        var week = await entries.ListAsync(e => e.UserId == userId && e.WorkDate >= start && e.WorkDate <= end, cancellationToken).ConfigureAwait(false);
        if (week.GroupBy(e => e.WorkDate).Any(day => day.Sum(e => e.HoursWorked) > MaxHoursPerDay))
        {
            throw TimesheetErrors.DayExceeds24();
        }

        var own = week.Where(e => e.TimesheetPeriodId == period.Id).ToList();
        period.TotalLoggedHours = own.Sum(e => e.HoursWorked);
        period.BillableHours = own.Where(e => e.IsBillable).Sum(e => e.HoursWorked);
        period.NonBillableHours = period.TotalLoggedHours - period.BillableHours;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
