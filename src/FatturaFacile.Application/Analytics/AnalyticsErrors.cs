// <copyright file="AnalyticsErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Analytics;

/// <summary>The refusals of the analytics endpoints.</summary>
public static class AnalyticsErrors
{
    /// <summary>The indicator does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownIndicator() => new("analytics_unknown_indicator", "Unknown indicator.", parameters: null);

    /// <summary>The breakdown dimension does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownDimension() => new("analytics_unknown_dimension", "Unknown dimension.", parameters: null);

    /// <summary>The saved report does not exist or is private to another user.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ReportNotFound() => new("analytics_report_not_found", "Saved report not found.", parameters: null);

    /// <summary>The caller cannot read the module of the indicator.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException IndicatorForbidden() =>
        new("analytics_indicator_forbidden", "Your role cannot read the data this indicator is drawn from.");

    /// <summary>Only the owner or an administrator changes a saved report.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException ReportNotManageable() =>
        new("analytics_report_not_manageable", "Only the owner or an administrator can change this saved report.");

    /// <summary>The date range is too long.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException CalendarRangeTooLong() =>
        new("analytics_calendar_range_too_long", "The period cannot be longer than 366 days.");

    /// <summary>The snapshot range is too long.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException SnapshotRangeTooLong() =>
        new("analytics_snapshot_range_too_long", "The range cannot exceed 400 days.");
}
