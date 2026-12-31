// <copyright file="MigrationValidationError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DataMigration;

/// <summary>One problem a dry run found in a staged row.</summary>
public sealed class MigrationValidationError : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the job.</summary>
    public Guid MigrationJobId { get; set; }

    /// <summary>Gets or sets the row number within the job.</summary>
    public int RowIndex { get; set; }

    /// <summary>Gets or sets the identifier of the record in the source system.</summary>
    public string? SourceRecordIdentifier { get; set; }

    /// <summary>Gets or sets the target entity code.</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the target field.</summary>
    public string FieldName { get; set; } = string.Empty;

    /// <summary>Gets or sets the rejected value.</summary>
    public string? RawValue { get; set; }

    /// <summary>Gets or sets the error code.</summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>Gets or sets a proposed value.</summary>
    public string? SuggestedFix { get; set; }

    /// <summary>Gets or sets a value indicating whether the row was corrected since.</summary>
    public bool IsResolved { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
