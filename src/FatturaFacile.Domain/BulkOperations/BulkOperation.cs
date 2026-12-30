// <copyright file="BulkOperation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BulkOperations;

/// <summary>One bulk import, export, update or merge and its progress.</summary>
public sealed class BulkOperation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member who started the operation.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the type, one of <see cref="BulkOperationTypes"/>.</summary>
    public string Type { get; set; } = BulkOperationTypes.Import;

    /// <summary>Gets or sets the key of the entity.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, one of <see cref="BulkOperationStatuses"/>.</summary>
    public string Status { get; set; } = BulkOperationStatuses.Pending;

    /// <summary>Gets or sets the name of the uploaded or produced file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the storage path of the uploaded file.</summary>
    public string? FilePath { get; set; }

    /// <summary>Gets or sets the storage path of the produced file.</summary>
    public string? OutputPath { get; set; }

    /// <summary>Gets or sets the number of data rows.</summary>
    public int TotalRows { get; set; }

    /// <summary>Gets or sets the number of processed rows.</summary>
    public int ProcessedRows { get; set; }

    /// <summary>Gets or sets the number of rows written.</summary>
    public int SuccessRows { get; set; }

    /// <summary>Gets or sets the number of rejected rows.</summary>
    public int ErrorRows { get; set; }

    /// <summary>Gets or sets the number of duplicate rows.</summary>
    public int DuplicateRows { get; set; }

    /// <summary>Gets or sets the JSON document with the file, options and result summaries.</summary>
    public string MetadataJson { get; set; } = "{}";

    /// <summary>Gets or sets why the operation failed.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Gets or sets when the run started.</summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>Gets or sets when the run ended.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the operation was rolled back.</summary>
    public DateTime? RolledBackAt { get; set; }

    /// <summary>Gets or sets the concurrency version, raised by every state change.</summary>
    public int Version { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
