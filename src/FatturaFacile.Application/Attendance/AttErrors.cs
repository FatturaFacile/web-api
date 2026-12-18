// <copyright file="AttErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Attendance;

/// <summary>The errors of the attendance module.</summary>
public static class AttErrors
{
    /// <summary>The geofence site does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SiteNotFound() => new("att_site_not_found", "Geofence site not found.", parameters: null);

    /// <summary>Another site uses the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException SiteCodeTaken() => new("att_site_code_taken", "code", "Another site already uses this code.");

    /// <summary>The employee records the daily duration, not punches.</summary>
    /// <param name="mode">The recording mode.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PunchesNotAllowed(string mode) => new(
        "att_punches_not_allowed",
        "event_type",
        $"This employee records the daily duration ({mode}), not punches.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["mode"] = mode });

    /// <summary>The employee records punches, not the daily duration.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DailyEntryNotAllowed() =>
        new("att_daily_entry_not_allowed", "work_date", "This employee records punches, not a daily duration.");

    /// <summary>The day of a daily entry is in the future.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DayInFuture() => new("att_event_in_future", "work_date", "A day in the future cannot be recorded.");

    /// <summary>The position cannot be verified before the employee accepted the privacy notice.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException GpsConsentRequired() => new(
        "att_gps_consent_required",
        "latitude",
        "Position verification needs the employee to accept the privacy notice first (art. 4 L. 300/1970, GDPR).");

    /// <summary>The punch is outside every geofence and the company blocks it.</summary>
    /// <param name="siteId">The closest site.</param>
    /// <param name="distanceMeters">The distance from it.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OutsideGeofence(Guid? siteId, int? distanceMeters) => new(
        "att_outside_geofence_blocked",
        "latitude",
        "Clocking in or out outside the authorized geofence zone is blocked by company policy.",
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["site_id"] = siteId?.ToString("D"),
            ["distance_meters"] = distanceMeters,
        });

    /// <summary>The instant of a punch is in the future.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EventInFuture() => new("att_event_in_future", "occurred_at", "A punch in the future cannot be recorded.");

    /// <summary>The month of the day is closed for payroll.</summary>
    /// <param name="day">The local day.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PeriodClosed(DateOnly day) => new(
        "att_period_closed",
        "The day is closed for payroll.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["work_date"] = day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });

    /// <summary>The timesheet does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TimesheetNotFound() => new("att_timesheet_not_found", "Timesheet not found.", parameters: null);

    /// <summary>The correction request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CorrectionNotFound() => new("att_correction_not_found", "Correction request not found.", parameters: null);

    /// <summary>The correction request was already decided.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CorrectionAlreadyReviewed() => new("att_correction_already_reviewed", "The correction request was already decided.");

    /// <summary>The same correction is already waiting.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CorrectionAlreadyPending() => new("att_correction_already_pending", "The same correction request is already waiting for a decision.");

    /// <summary>Nobody decides a request about the own time.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException SelfReviewForbidden() => new("att_self_review_forbidden", "Nobody decides or enters punches about the own time.");

    /// <summary>The requested instant is not on the day of the correction.</summary>
    /// <param name="day">The local day.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TimestampOutsideDay(DateOnly day) => new(
        "att_timestamp_outside_day",
        "requested_timestamp",
        "The requested time must fall on the day of the correction or on the day after it.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["work_date"] = day.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });

    /// <summary>The same punch was already recorded.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PunchAlreadyRecorded() => new("att_punch_already_recorded", "A punch of the same kind was already recorded for this minute.");

    /// <summary>A manual posting needs a reason.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AdjustmentReasonRequired() => new("att_adjustment_reason_required", "reason", "The adjustment needs a reason.");

    /// <summary>The employee of a request is not known.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmployeeNotFound() => new("att_employee_not_found", "Employee not found.", parameters: null);

    /// <summary>The terminal token is missing, unknown, revoked or wrong.</summary>
    /// <returns>The exception to throw.</returns>
    public static UnauthenticatedException TerminalUnauthorized() => new("att_terminal_unauthorized", "The terminal token is not valid.");

    /// <summary>The badge belongs to nobody.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException BadgeUnknown() => new("att_badge_unknown", "badge_identifier", "The badge is not assigned to any employee.");

    /// <summary>The punch is older than the last one of the employee.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EventOutOfOrder() => new("att_event_out_of_order", "occurred_at", "A punch older than the last one of the employee cannot be recorded.");

    /// <summary>Another employee already carries the badge.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException BadgeTaken() => new("att_badge_taken", "badge_identifier", "Another employee already carries this badge.");

    /// <summary>The waiver of the recording needs a salary above the threshold and a signed waiver.</summary>
    /// <param name="minimumSalary">The lowest salary (exclusive), in francs.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException WaiverRequirementsNotMet(decimal minimumSalary) => new(
        "att_waiver_requirements_not_met",
        "swiss_seco_regime",
        "The waiver of the time recording needs an annual gross salary above the threshold and a signed individual waiver.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["minimum_salary"] = minimumSalary });

    /// <summary>The last day of a report is before the first one.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException RangeInvalid() => new("att_range_invalid", "to", "The end of the period must not be before its start.");

    /// <summary>A report covers more days than allowed.</summary>
    /// <param name="maximumDays">The longest period.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException RangeTooLong(int maximumDays) => new(
        "att_range_too_long",
        "to",
        "The period is longer than the maximum allowed.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["maximum_days"] = maximumDays });
}
