// <copyright file="ExportRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Analytics;

/// <summary>One execution of an export: the on-demand exports and the scheduled ones.</summary>
public sealed class ExportRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the company (set from the tenant context).</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user the export ran as.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the saved report, if any.</summary>
    public Guid? DesignedReportId { get; set; }

    /// <summary>Gets or sets the schedule, if any.</summary>
    public Guid? ScheduleId { get; set; }

    /// <summary>Gets or sets the dataset.</summary>
    public string Dataset { get; set; } = string.Empty;

    /// <summary>Gets or sets the file format.</summary>
    public string Format { get; set; } = string.Empty;

    /// <summary>Gets or sets the regional locale.</summary>
    public string? Locale { get; set; }

    /// <summary>Gets or sets the status (running, completed or failed).</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the rows of the file.</summary>
    public int RowCount { get; set; }

    /// <summary>Gets or sets a value indicating whether rows were left out.</summary>
    public bool Truncated { get; set; }

    /// <summary>Gets or sets the duration in milliseconds.</summary>
    public int? DurationMs { get; set; }

    /// <summary>Gets or sets the size of the file.</summary>
    public long? SizeBytes { get; set; }

    /// <summary>Gets or sets the error.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets the download name of the stored file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the storage path of the file; null when no file is kept.</summary>
    public string? StoragePath { get; set; }

    /// <summary>Sets the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
