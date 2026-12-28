// <copyright file="DataExportErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DataExport;

/// <summary>The refusals of the data export endpoints.</summary>
public static class DataExportErrors
{
    /// <summary>The export does not exist or is not visible.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException JobNotFound() => new("data_export_not_found", "Export not found.", parameters: null);

    /// <summary>The schedule does not exist or is not visible.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ScheduleNotFound() => new("data_export_schedule_not_found", "Schedule not found.", parameters: null);

    /// <summary>The dataset does not exist.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownDataset() => new("data_export_unknown_dataset", "Unknown dataset.", parameters: null);

    /// <summary>The stored file is gone.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException FileGone() => new("data_export_file_gone", "The file is no longer available.", parameters: null);

    /// <summary>The export has no downloadable file.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException NotDownloadable() =>
        new("data_export_not_downloadable", "The export is not completed or its file has expired.");

    /// <summary>Only a failed export is retried.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException NotFailed() => new("data_export_not_failed", "Only a failed export can be retried.");

    /// <summary>The download link is altered or expired.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException LinkInvalid() => new("data_export_link_invalid", "The download link is invalid or has expired.");

    /// <summary>The API key lacks the scope.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException ScopeMissing() => new("data_export_scope_missing", "The API key lacks the reporting.read scope.");

    /// <summary>The export would be too large.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException TooLarge() =>
        new("data_export_too_large", "There is too much data for one export: narrow the period.");
}
