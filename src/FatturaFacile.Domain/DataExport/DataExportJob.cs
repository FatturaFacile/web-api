// <copyright file="DataExportJob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DataExport;

/// <summary>History row of one export: who asked for which dataset and period, how it went and where the file is.</summary>
public sealed class DataExportJob : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IOptimisticallyLocked
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the user the export runs for.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the schedule that requested it, if any.</summary>
    public Guid? ScheduleId { get; set; }

    /// <summary>Gets or sets the dataset.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = DataExportStatuses.Queued;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly? PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly? PeriodTo { get; set; }

    /// <summary>Gets or sets the download name.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the content type.</summary>
    public string? ContentType { get; set; }

    /// <summary>Gets or sets the storage path; null when no file is kept.</summary>
    public string? StoragePath { get; set; }

    /// <summary>Gets or sets the size of the file.</summary>
    public long? SizeBytes { get; set; }

    /// <summary>Gets or sets the rows of the file.</summary>
    public int? RowCount { get; set; }

    /// <summary>Gets or sets why the export failed.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets when the run started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the run ended.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the file is removed.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Gets the version used as concurrency token.</summary>
    public int LockVersion { get; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the company.</summary>
    /// <param name="companyId">The company.</param>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Whether a stored file can still be downloaded.</summary>
    /// <param name="now">The UTC instant.</param>
    /// <returns>True when completed, stored and not expired.</returns>
    public bool IsDownloadable(DateTime now) =>
        string.Equals(Status, DataExportStatuses.Completed, StringComparison.Ordinal) && StoragePath is not null && (ExpiresAt is null || ExpiresAt > now);
}
