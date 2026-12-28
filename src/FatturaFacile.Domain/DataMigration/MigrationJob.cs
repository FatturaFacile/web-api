// <copyright file="MigrationJob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DataMigration;

/// <summary>One guided data migration: the staged file and its progress.</summary>
public sealed class MigrationJob : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the member who uploaded the file.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the source system code.</summary>
    public string SourceSystem { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON array of target entity codes.</summary>
    public string TargetEntitiesJson { get; set; } = "[]";

    /// <summary>Gets or sets the status, one of <see cref="MigrationJobStatuses"/>.</summary>
    public string Status { get; set; } = MigrationJobStatuses.Uploaded;

    /// <summary>Gets or sets a value indicating whether the last dry run passed.</summary>
    public bool DryRunPassed { get; set; }

    /// <summary>Gets or sets the number of staged rows.</summary>
    public int TotalRows { get; set; }

    /// <summary>Gets or sets the number of imported rows.</summary>
    public int ImportedRows { get; set; }

    /// <summary>Gets or sets the number of rows with errors.</summary>
    public int ErrorRows { get; set; }

    /// <summary>Gets or sets the JSON document with the file, mappings and transformations.</summary>
    public string MetadataJson { get; set; } = "{}";

    /// <summary>Gets or sets the JSON summary of the last dry run.</summary>
    public string? DryRunSummaryJson { get; set; }

    /// <summary>Gets or sets the JSON list of the created records.</summary>
    public string? ManifestJson { get; set; }

    /// <summary>Gets or sets when the last dry run ran.</summary>
    public DateTime? DryRunAt { get; set; }

    /// <summary>Gets or sets when the rows were imported.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets when the import was rolled back.</summary>
    public DateTime? RolledBackAt { get; set; }

    /// <summary>Gets or sets the concurrency version, raised by every state change.</summary>
    public int Version { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
