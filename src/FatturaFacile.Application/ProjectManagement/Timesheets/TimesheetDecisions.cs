// <copyright file="TimesheetDecisions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The effects of the two approval levels.</summary>
/// <param name="sheets">The weeks.</param>
/// <param name="entries">The time entries.</param>
/// <param name="projects">The projects.</param>
/// <param name="tasks">The tasks.</param>
/// <param name="nodes">The WBS nodes.</param>
/// <param name="costing">The job costing.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class TimesheetDecisions(
    WeeklyTimesheets sheets,
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjProject> projects,
    IRepository<PrjTask> tasks,
    IRepository<PrjWbsNode> nodes,
    ProjectCosting costing,
    PrjJournal journal,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Approves the week once the line manager and every project manager have approved it.</summary>
    /// <param name="period">The week.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task FinalizeAsync(PrjTimesheetPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return FinalizeCoreAsync(period, cancellationToken);
    }

    /// <summary>Sends a submitted week back to the employee.</summary>
    /// <param name="period">The week.</param>
    /// <param name="reason">The reason.</param>
    /// <param name="flaggedEntryId">The entry the project manager objected to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="ConflictException">The state does not allow it.</exception>
    public Task ReturnAsync(PrjTimesheetPeriod period, string reason, Guid? flaggedEntryId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return ReturnCoreAsync(period, reason, flaggedEntryId, cancellationToken);
    }

    /// <summary>Books the labour cost of an entry, locks it and adds its hours to the task and WBS node.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task BookAsync(PrjTimeEntry entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return BookCoreAsync(entry, cancellationToken);
    }

    private async Task FinalizeCoreAsync(PrjTimesheetPeriod period, CancellationToken cancellationToken)
    {
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(period.Status, PrjTimesheetVocabulary.Submitted, StringComparison.Ordinal) || period.LineManagerApprovedAt is null)
        {
            return;
        }

        var week = await sheets.EntriesAsync(period.Id, cancellationToken).ConfigureAwait(false);
        if (week.Count == 0 || week.Any(e => !string.Equals(e.ApprovalStatus, PrjTimesheetVocabulary.Approved, StringComparison.Ordinal)))
        {
            return;
        }

        foreach (var entry in week)
        {
            await BookAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        period.Status = PrjTimesheetVocabulary.Approved;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task ReturnCoreAsync(PrjTimesheetPeriod period, string reason, Guid? flaggedEntryId, CancellationToken cancellationToken)
    {
        if (!string.Equals(period.Status, PrjTimesheetVocabulary.Submitted, StringComparison.Ordinal))
        {
            throw TimesheetErrors.RejectPeriodOnlySubmitted(period.Status);
        }

        var now = clock.GetUtcNow().UtcDateTime;
        var week = await sheets.EntriesAsync(period.Id, cancellationToken).ConfigureAwait(false);
        foreach (var entry in week)
        {
            var flagged = entry.Id == flaggedEntryId;
            entry.Status = PrjTimesheetVocabulary.EntryRejected;
            entry.ApprovalStatus = flagged ? PrjTimesheetVocabulary.Rejected : PrjTimesheetVocabulary.Pending;
            entry.PmRejectionReason = flagged ? reason : null;
            entry.RejectedBy = currentUser.UserId;
            entry.RejectedAt = now;
            entry.RejectionReason = reason;
            entries.Update(entry);
        }

        period.Status = PrjTimesheetVocabulary.Rejected;
        period.RejectedBy = currentUser.UserId;
        period.RejectedAt = now;
        period.RejectionReason = reason;
        period.LineManagerApprovedBy = null;
        period.LineManagerApprovedAt = null;

        foreach (var projectId in week.Select(e => e.ProjectId).Distinct())
        {
            if (await projects.GetByIdAsync(projectId, cancellationToken).ConfigureAwait(false) is { } project)
            {
                await journal.RecordAsync(project, "timesheet_week_rejected", $"Rejected week {period.WeekIso}: {reason}", before: null, after: null, cancellationToken).ConfigureAwait(false);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task BookCoreAsync(PrjTimeEntry entry, CancellationToken cancellationToken)
    {
        var project = await sheets.ProjectForTimeAsync(entry.ProjectId, "entry_ids", cancellationToken).ConfigureAwait(false);
        var date = entry.WorkDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var cost = await costing.RecordAsync(
            project,
            new CostBooking
            {
                Category = "labour",
                SourceType = PrjCostVocabulary.TimesheetSource,
                SourceId = entry.Id,
                Quantity = entry.HoursWorked,
                UnitCost = entry.CostRate,
                TotalCost = entry.TotalCost,
                IncurredDate = entry.WorkDate,
                TaskId = entry.TaskId,
                Uom = "HR",
                IsBillable = entry.IsBillable,
                Description = "Timesheet " + date,
            },
            cancellationToken).ConfigureAwait(false);

        entry.Status = PrjTimesheetVocabulary.EntryApproved;
        entry.ApprovedBy = currentUser.UserId;
        entry.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        entry.CostEntryId = cost.Id;
        entry.BillingStatus = entry.IsBillable ? PrjTimesheetVocabulary.ReadyToBill : PrjTimesheetVocabulary.Unbilled;
        entries.Update(entry);

        if (entry.TaskId is { } taskId && await tasks.GetByIdAsync(taskId, cancellationToken).ConfigureAwait(false) is { } task)
        {
            task.ActualHours += entry.HoursWorked;
        }

        if (entry.WbsNodeId is { } nodeId && await nodes.GetByIdAsync(nodeId, cancellationToken).ConfigureAwait(false) is { } node)
        {
            node.ActualHours += entry.HoursWorked;
        }

        await journal.RecordAsync(project, "timesheet_approved", $"Approved {entry.HoursWorked.ToString(CultureInfo.InvariantCulture)}h of {date}", before: null, after: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
