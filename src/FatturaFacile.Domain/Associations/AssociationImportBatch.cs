// <copyright file="AssociationImportBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A CSV being imported: the analysed rows wait here, protected, for the confirmation ("assoc_import_batches").</summary>
public sealed class AssociationImportBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name of the uploaded file.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the status: preview or committed.</summary>
    public string Status { get; set; } = "preview";

    /// <summary>Gets or sets the protected JSON of the analysed rows; emptied on confirmation.</summary>
    public string? RowsProtected { get; set; }

    /// <summary>Gets or sets the JSON of the counts.</summary>
    public string SummaryJson { get; set; } = "{}";

    /// <summary>Gets or sets when the import was applied (UTC).</summary>
    public DateTime? CommittedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
