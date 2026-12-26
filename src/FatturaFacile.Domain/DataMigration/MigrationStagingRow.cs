// <copyright file="MigrationStagingRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DataMigration;

/// <summary>One row of the uploaded file, before it is imported.</summary>
public sealed class MigrationStagingRow : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the job.</summary>
    public Guid MigrationJobId { get; set; }

    /// <summary>Gets or sets the row number within the job.</summary>
    public int RowIndex { get; set; }

    /// <summary>Gets or sets the target entity code.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the record in the source system.</summary>
    public string? SourceRecordIdentifier { get; set; }

    /// <summary>Gets or sets the JSON object with the values of the file.</summary>
    public string RawJson { get; set; } = "{}";

    /// <summary>Gets or sets the JSON object with the mapped values of the last dry run.</summary>
    public string? MappedJson { get; set; }

    /// <summary>Gets or sets a value indicating whether the row passed the last dry run.</summary>
    public bool IsValid { get; set; }

    /// <summary>Gets or sets a value indicating whether the row was imported.</summary>
    public bool IsImported { get; set; }

    /// <summary>Gets or sets the record the row created.</summary>
    public Guid? ImportedRecordId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
