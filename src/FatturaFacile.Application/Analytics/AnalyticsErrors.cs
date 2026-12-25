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

    /// <summary>The dataset does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownDataset() => new("analytics_unknown_dataset", "Unknown dataset.", parameters: null);

    /// <summary>The designed report does not exist or is private to another user.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DesignedReportNotFound() =>
        new("analytics_designed_report_not_found", "Report not found.", parameters: null);

    /// <summary>The caller cannot read the module of the dataset.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException DatasetForbidden() =>
        new("analytics_dataset_forbidden", "Your role cannot read the data of this dataset.");

    /// <summary>Only the owner or an administrator changes a designed report.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException DesignedReportNotManageable() =>
        new("analytics_designed_report_not_manageable", "Only the owner or an administrator can change this report.");

    /// <summary>There are too many records to aggregate.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException ReportTooLarge() =>
        new("analytics_report_too_large", "There is too much data for this report: narrow the period.");

    /// <summary>The schedule does not exist or is not the caller's.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ScheduleNotFound() =>
        new("analytics_schedule_not_found", "Schedule not found.", parameters: null);

    /// <summary>The download link is altered or expired.</summary>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException DownloadLinkInvalid() =>
        new("analytics_download_link_invalid", "The download link is invalid or has expired.");

    /// <summary>The file of the run does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ExportFileNotFound() =>
        new("analytics_export_file_not_found", "Export file not found.", parameters: null);

    /// <summary>The matrix has too many cells.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException PivotTooLarge() =>
        new("analytics_pivot_too_large", "The pivot table is too large: use fewer or coarser groupings.");
}
