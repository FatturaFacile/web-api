// <copyright file="BackgroundTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PlatformScalability;

/// <summary>A long running export or import, tracked so a user can poll its progress and download its result.</summary>
public sealed class BackgroundTask : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the user who started the task.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the type ("export", "import.contacts" or "import.products").</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the logical queue ("reports" or "imports").</summary>
    public string Queue { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = BackgroundTaskStatuses.Pending;

    /// <summary>Gets or sets the display title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the progress, 0 to 100.</summary>
    public int Progress { get; set; }

    /// <summary>Gets or sets the rows to process, when known.</summary>
    public int? TotalRows { get; set; }

    /// <summary>Gets or sets the processed rows.</summary>
    public int ProcessedRows { get; set; }

    /// <summary>Gets or sets the rejected rows.</summary>
    public int FailedRows { get; set; }

    /// <summary>Gets or sets how many times the task was started.</summary>
    public int Attempts { get; set; }

    /// <summary>Gets or sets the parameters as JSON.</summary>
    public string Parameters { get; set; } = "{}";

    /// <summary>Gets or sets the outcome summary as JSON.</summary>
    public string? Result { get; set; }

    /// <summary>Gets or sets the machine readable failure code.</summary>
    public string? ErrorCode { get; set; }

    /// <summary>Gets or sets the failure message.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets the storage path of the uploaded file.</summary>
    public string? InputPath { get; set; }

    /// <summary>Gets or sets the storage path of the result file.</summary>
    public string? ArtifactPath { get; set; }

    /// <summary>Gets or sets the download name of the result file.</summary>
    public string? ArtifactName { get; set; }

    /// <summary>Gets or sets the content type of the result file.</summary>
    public string? ArtifactMime { get; set; }

    /// <summary>Gets or sets the storage path of the rejected rows report.</summary>
    public string? ErrorReportPath { get; set; }

    /// <summary>Gets or sets when the run started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the run ended.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <summary>Gets or sets when a cancellation was requested.</summary>
    public DateTime? CancelRequestedAt { get; set; }

    /// <summary>Gets or sets when the task and its files are removed.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Sets the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
