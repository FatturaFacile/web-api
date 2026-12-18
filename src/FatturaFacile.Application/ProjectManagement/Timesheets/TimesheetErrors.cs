// <copyright file="TimesheetErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>The failures of timesheets.</summary>
public static class TimesheetErrors
{
    /// <summary>Weekly timesheet not found.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException PeriodNotFound() => new("prj_time_period_not_found", "Weekly timesheet not found.", parameters: null);

    /// <summary>Timesheet entry not found.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException EntryNotFound() => new("prj_time_entry_not_found", "Timesheet entry not found.", parameters: null);

    /// <summary>Only draft or rejected weeks can be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException Locked(string status) =>
        new("prj_time_week_locked", "Only draft or rejected weeks can be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only submitted weeks can be approved.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ApprovePeriodOnlySubmitted(string status) =>
        new("prj_time_week_approve_only_submitted", "Only submitted weeks can be approved.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only submitted weeks can be rejected.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException RejectPeriodOnlySubmitted(string status) =>
        new("prj_time_week_reject_only_submitted", "Only submitted weeks can be rejected.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only approved weeks can be locked.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException LockOnlyApproved(string status) =>
        new("prj_time_week_lock_only_approved", "Only approved weeks can be locked.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only submitted entries can be approved.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ApproveEntryOnlySubmitted(string status) =>
        new("prj_time_approve_only_submitted", "Only submitted entries can be approved.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Only submitted entries can be rejected.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException RejectEntryOnlySubmitted(string status) =>
        new("prj_time_reject_only_submitted", "Only submitted entries can be rejected.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The project is closed to time.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The failure.</returns>
    public static ConflictException ProjectClosedForTime(string status) =>
        new("prj_time_project_closed", "The project is closed to time.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Hours are logged on the project.</summary>
    /// <returns>The failure.</returns>
    public static ConflictException ProjectHasTime() => new("prj_project_has_time", "Hours are logged on the project.");

    /// <summary>There are no hours to submit for this week.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NothingToSubmit() => new("prj_time_nothing_to_submit", "week_iso", "There are no hours to submit for this week.");

    /// <summary>The hours differ from the clocked attendance: confirm the difference to submit the week.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException DiscrepancyNotAcknowledged() => new("prj_time_discrepancy", "acknowledge_discrepancy", "The hours differ from the clocked attendance: confirm the difference to submit the week.");

    /// <summary>The activity type does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException UnknownActivity(string field) => new("prj_time_unknown_activity", field, "The activity type does not exist.");

    /// <summary>The date is not in the week.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException DateOutsideWeek(string field) => new("prj_time_date_outside_week", field, "The date is not in the week.");

    /// <summary>The project does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException UnknownProject(string field) => new("prj_time_unknown_project", field, "The project does not exist.");

    /// <summary>The ticket does not exist.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException UnknownTicket(string field) => new("prj_time_unknown_ticket", field, "The ticket does not exist.");

    /// <summary>The WBS node does not belong to the project.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException NodeNotInProject(string field) => new("prj_time_node_not_in_project", field, "The WBS node does not belong to the project.");

    /// <summary>No cost and billing rate is configured for this person on this date.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException RateMissing() => new("prj_time_rate_missing", "rows", "No cost and billing rate is configured for this person on this date.");

    /// <summary>A day cannot hold more than 24 hours.</summary>
    /// <returns>The failure.</returns>
    public static FieldRuleViolationException DayExceeds24() => new("prj_time_day_exceeds_24", "rows", "A day cannot hold more than 24 hours.");

    /// <summary>Refuses a change to an entry already sent or approved.</summary>
    /// <param name="status">The status of the entry.</param>
    /// <returns>The exception.</returns>
    public static ConflictException EntryLocked(string status) => new("prj_time_entry_locked", "Only draft or rejected entries can be changed.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>Refuses a single decision on an entry of a weekly sheet.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException EntryInWeek() => new("prj_time_entry_in_week", "The entry belongs to a weekly timesheet: decide it in the weekly approvals.");

    /// <summary>Refuses more overtime than hours.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OvertimeRange() => new("prj_time_overtime_range", "overtime_hours", "The overtime cannot exceed the hours worked.");

    /// <summary>Refuses a timer action without a timer.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException NoTimer() => new("prj_timer_none_running", "No timer is running.");

    /// <summary>Refuses a second pause.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException AlreadyPaused() => new("prj_timer_already_paused", "The timer is already paused.");

    /// <summary>Refuses to resume a running timer.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException NotPaused() => new("prj_timer_not_paused", "The timer is not paused.");

    /// <summary>Refuses a second rate card for the same target and days.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RateCardOverlaps() => new("prj_rate_card_overlaps", "valid_from", "A rate card already covers these days.");

    /// <summary>Rate card not found.</summary>
    /// <returns>The failure.</returns>
    public static EntityNotFoundException RateCardNotFound() => new("prj_rate_card_not_found", "Rate card not found.", parameters: null);

    /// <summary>Refuses to delete a task with logged hours.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException TaskHasTime() => new("prj_task_has_time", "Hours are logged on the task.");
}
