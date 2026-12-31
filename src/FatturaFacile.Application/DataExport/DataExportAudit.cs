// <copyright file="DataExportAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.DataExport;

/// <summary>Writes what happens to the exported data in the audit ledger.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class DataExportAudit(IAuditLedger ledger)
{
    /// <summary>An export was requested.</summary>
    public const string Requested = "DATA_EXPORT_REQUESTED";

    /// <summary>A failed export was queued again.</summary>
    public const string Retried = "DATA_EXPORT_RETRIED";

    /// <summary>An export was built.</summary>
    public const string Completed = "DATA_EXPORT_COMPLETED";

    /// <summary>An export failed.</summary>
    public const string Failed = "DATA_EXPORT_FAILED";

    /// <summary>A download link was issued.</summary>
    public const string LinkCreated = "DATA_EXPORT_LINK_CREATED";

    /// <summary>A stored export was downloaded through its link.</summary>
    public const string Downloaded = "DATA_EXPORT_DOWNLOADED";

    /// <summary>A dataset was downloaded as CSV.</summary>
    public const string DatasetDownloaded = "DATA_EXPORT_CSV_DOWNLOADED";

    /// <summary>The accountant archive was downloaded.</summary>
    public const string ArchiveDownloaded = "DATA_EXPORT_ARCHIVE_DOWNLOADED";

    /// <summary>The reporting feed was read.</summary>
    public const string FeedRead = "DATA_EXPORT_FEED_READ";

    /// <summary>A spreadsheet was imported.</summary>
    public const string Imported = "DATA_EXPORT_SPREADSHEET_IMPORTED";

    /// <summary>A schedule was created.</summary>
    public const string ScheduleCreated = "DATA_EXPORT_SCHEDULE_CREATED";

    /// <summary>A schedule was changed.</summary>
    public const string ScheduleUpdated = "DATA_EXPORT_SCHEDULE_UPDATED";

    /// <summary>A schedule was deleted.</summary>
    public const string ScheduleDeleted = "DATA_EXPORT_SCHEDULE_DELETED";

    private const string ModuleCode = "DATA_EXPORT";

    /// <summary>Records an event.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceId">The export, the schedule or the dataset.</param>
    /// <param name="details">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task; the entry is stored with the changes of the caller.</returns>
    public Task AppendAsync(string action, string resourceId, IReadOnlyDictionary<string, object?>? details, CancellationToken cancellationToken) =>
        ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, "DataExport", resourceId, After: details), cancellationToken);
}
