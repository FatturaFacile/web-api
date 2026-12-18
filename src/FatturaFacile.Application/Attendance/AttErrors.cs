// <copyright file="AttErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
}
